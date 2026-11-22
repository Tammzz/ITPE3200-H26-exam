using System.ComponentModel.DataAnnotations;
using System.Globalization;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Identity;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using RoomBooking.DAL;
using RoomBooking.Helpers;

namespace RoomBooking.Service;

public class AccountService : IAccountService
{
    private readonly UserManager<IdentityUser> _users;
    private readonly SignInManager<IdentityUser> _signIn;
    private readonly IStudentRepository _students;
    private readonly IStudentCreationService _studentCreation;
    private readonly TimeProvider _time;
    private readonly IConfiguration _configuration; // The Jwt settings: appsettings.json, and the signing key from user secrets
    private readonly ILogger<AccountService> _logger;

    public AccountService(UserManager<IdentityUser> users, SignInManager<IdentityUser> signIn, IStudentRepository students,
        IStudentCreationService studentCreation, TimeProvider time, IConfiguration configuration, ILogger<AccountService> logger)
    {
        _users = users;
        _signIn = signIn;
        _students = students;
        _studentCreation = studentCreation;
        _time = time;
        _configuration = configuration;
        _logger = logger;
    }

    public async Task<RegistrationResult> CreateAccount(string? email, string? password, StudentProfileInput profile) =>
        (await CreateAccountAndReturnUser(email, password, profile)).Result;

    public async Task<RegistrationResult> Register(string? email, string? password, StudentProfileInput profile)
    {
        var (result, user) = await CreateAccountAndReturnUser(email, password, profile);
        if (result.Status != ResultsFromRegistration.Registered || user == null)
            return result;

        // The token is created only after the transaction has committed both records.
        return result with { Token = await CreateToken(user) };
    }

    private async Task<(RegistrationResult Result, IdentityUser? User)> CreateAccountAndReturnUser(
        string? email, string? password, StudentProfileInput profile)
    {
        ArgumentNullException.ThrowIfNull(profile);
        // Email is trimmed and used as the username. The password is used exactly as entered.
        email = email?.Trim() ?? string.Empty;
        password ??= string.Empty;
        var user = new IdentityUser { UserName = email, Email = email };

        /* Check every field before saving, so the form can show all its problems at once.
        Profile rules are shared with profile editing. */
        var errors = StudentProfileValidator.Validate(StudentProfileValidator.Normalise(profile));
        var emailAlreadyRegistered = false;

        if (AccountFields.EmailFormatError(email) is string emailError)
            errors[AccountFields.Email] = emailError;
        else if (await _users.FindByEmailAsync(email) != null)
        {
            errors[AccountFields.Email] = AccountFields.EmailRegistered;
            emailAlreadyRegistered = true;
        }

        var passwordError = password.Length == 0 ? AccountFields.PasswordRequired : await CheckNewPassword(user, password);
        if (passwordError != null)
            errors[AccountFields.Password] = passwordError;

        if (errors.Count > 0)
            return (new(ResultsFromRegistration.InvalidFields, errors, emailAlreadyRegistered), null);

        /* The account and profile share one transaction on the request's DbContext.
        Disposing it without CommitAsync rolls back both, so a failed profile save leaves no account behind. */
        await using var transaction = await _students.StartTransaction();

        IdentityResult created;
        try
        {
            created = await _users.CreateAsync(user, password);
        }
        catch (DbUpdateException exception) when (exception.InnerException is SqliteException { SqliteExtendedErrorCode: 2067 })
        {
            // Two registrations with the same email can both pass the lookup above. Identity's unique username index stops the second.
            return (Duplicate(), null);
        }

        if (!created.Succeeded)
        {
            if (created.Errors.Any(error => error.Code is "DuplicateUserName" or "DuplicateEmail"))
                return (Duplicate(), null);

            _logger.LogWarning("[AccountService] Identity rejected a registration: {ErrorCodes}",
                string.Join(", ", created.Errors.Select(error => error.Code)));
            return (new(ResultsFromRegistration.Failed), null);
        }

        var student = await _studentCreation.TryCreateStudent(user.Id, profile);
        if (student.Status != ResultsFromStudentCreation.Created)
        {
            _logger.LogError("[AccountService] Student creation returned {Status} for new account {UserId}. Registration rolled back.",
                student.Status, user.Id);
            return (new(ResultsFromRegistration.Failed), null);
        }

        await transaction.CommitAsync();
        return (new(ResultsFromRegistration.Registered), user);

        static RegistrationResult Duplicate() => new(ResultsFromRegistration.InvalidFields,
            new Dictionary<string, string> { [AccountFields.Email] = AccountFields.EmailRegistered }, EmailAlreadyRegistered: true);
    }

    public async Task<SignInOutcome> SignIn(string? email, string? password)
    {
        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrEmpty(password))
            return new(ResultsFromSignIn.Failed);

        // An unknown email and a wrong password give the same result, so sign-in does not reveal which accounts exist.
        var user = await _users.FindByEmailAsync(email.Trim());
        if (user == null)
            return new(ResultsFromSignIn.Failed);

        /* lockoutOnFailure counts this failure. The fifth failure in a row locks sign-in for five minutes (Program.cs).
        CheckPasswordSignInAsync only checks the password and signs nothing in. The token is created below. */
        var check = await _signIn.CheckPasswordSignInAsync(user, password, lockoutOnFailure: true);
        if (check.IsLockedOut)
            return new(ResultsFromSignIn.LockedOut);
        if (!check.Succeeded)
            return new(ResultsFromSignIn.Failed);

        if (await _students.FindStudentByUserId(user.Id) == null)
        {
            _logger.LogError("[AccountService] Account {UserId} has no Student profile. Sign-in was blocked.", user.Id);
            return new(ResultsFromSignIn.AccountUnavailable);
        }

        return new(ResultsFromSignIn.SignedIn, await CreateToken(user));
    }

    public async Task SignOut(ClaimsPrincipal principal)
    {
        // A new security stamp makes every token for this account fail its next check (AccountSession), on every device.
        var user = await _users.GetUserAsync(principal);
        if (user != null)
            await _users.UpdateSecurityStampAsync(user);
    }

    public async Task<PasswordChangeResult> ChangePassword(ClaimsPrincipal principal, string? currentPassword, string? newPassword)
    {
        var user = await _users.GetUserAsync(principal);
        if (user == null)
            return new(ResultsFromPasswordChange.AccountNotFound);

        var errors = new Dictionary<string, string>();
        if (string.IsNullOrEmpty(currentPassword))
            errors[AccountFields.CurrentPassword] = AccountFields.CurrentPasswordRequired;

        var newPasswordError = string.IsNullOrEmpty(newPassword) ? AccountFields.NewPasswordRequired : await CheckNewPassword(user, newPassword);
        if (newPasswordError != null)
            errors[AccountFields.NewPassword] = newPasswordError;

        if (errors.Count > 0)
            return new(ResultsFromPasswordChange.InvalidFields, errors);

        // Identity verifies the current password, saves the new hash and changes the security stamp in one update.
        var changed = await _users.ChangePasswordAsync(user, currentPassword!, newPassword!);
        if (!changed.Succeeded)
        {
            if (changed.Errors.Any(error => error.Code == "PasswordMismatch"))
                return new(ResultsFromPasswordChange.WrongCurrentPassword);

            _logger.LogWarning("[AccountService] Identity rejected a password change for {UserId}: {ErrorCodes}",
                user.Id, string.Join(", ", changed.Errors.Select(error => error.Code)));
            return new(ResultsFromPasswordChange.Failed);
        }

        // Identity changed the security stamp, so every token for this account fails its next check, this one included.
        // The student signs in again.
        return new(ResultsFromPasswordChange.Changed);
    }

    /* Runs Identity's password validators (length plus AccountPasswordValidator) without saving,
    and turns their codes into one field message. Returns null when the password is allowed. */
    private async Task<string?> CheckNewPassword(IdentityUser user, string password)
    {
        var codes = new List<string>();
        foreach (var validator in _users.PasswordValidators)
        {
            var result = await validator.ValidateAsync(_users, user, password);
            codes.AddRange(result.Errors.Select(error => error.Code));
        }

        if (codes.Count == 0) return null;
        if (codes.Contains("PasswordTooShort") || codes.Contains(AccountPasswordRules.TooLongCode)) return AccountFields.PasswordLength;
        if (codes.Contains(AccountPasswordRules.TooCommonCode)) return AccountFields.PasswordCommon;

        // No other password rules are configured, so any other code is unexpected.
        _logger.LogWarning("[AccountService] Unexpected password validation codes: {ErrorCodes}", string.Join(", ", codes));
        return AccountFields.PasswordLength;
    }

    /* The sign-in token. It holds the security stamp and lasts 8 hours (spec 02). It has no "sub" claim: JwtBearer
    would read it as a second user id, and UserManager.GetUserId would then get the email instead of the account id. */
    private async Task<AccessToken> CreateToken(IdentityUser user)
    {
        var jwtKey = _configuration["Jwt:Key"]; // The secret key used for the signature, from user secrets (README)
        if (string.IsNullOrEmpty(jwtKey)) // Ensure the key is not null or empty
        {
            _logger.LogError("[AccountService] JWT key is missing from configuration");
            throw new InvalidOperationException("JWT key is missing from configuration");
        }
        var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey));
        var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256); // Signs the token with HMAC-SHA256

        // Whole seconds, as the token stores its times, so ExpiresUtc in the response matches the token exactly.
        var now = DateTimeOffset.FromUnixTimeSeconds(_time.GetUtcNow().ToUnixTimeSeconds());
        var expiresUtc = now.UtcDateTime.AddHours(_configuration.GetValue<int>("Jwt:LifetimeHours")); // 8 hours (spec 02)

        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, user.Id), // Id of the user. CurrentStudentService and the suggestion rate limit read it
            // The security stamp. AccountSession compares it on every request, so sign-out and password changes end the token
            new Claim(_users.Options.ClaimsIdentity.SecurityStampClaimType, await _users.GetSecurityStampAsync(user)),
            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()), // Id for the token
            new Claim(JwtRegisteredClaimNames.Iat, now.ToUnixTimeSeconds().ToString(CultureInfo.InvariantCulture),
                ClaimValueTypes.Integer64) // Issued at, as a number
        };

        var token = new JwtSecurityToken(
            issuer: _configuration["Jwt:Issuer"],
            audience: _configuration["Jwt:Audience"],
            claims: claims,
            expires: expiresUtc,
            signingCredentials: credentials);

        _logger.LogInformation("[AccountService] Sign-in token created for account {UserId}", user.Id);
        return new AccessToken(new JwtSecurityTokenHandler().WriteToken(token), expiresUtc);
    }
}
