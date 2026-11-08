using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
using Microsoft.AspNetCore.Identity;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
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
    private readonly ILogger<AccountService> _logger;

    public AccountService(UserManager<IdentityUser> users, SignInManager<IdentityUser> signIn, IStudentRepository students,
        IStudentCreationService studentCreation, TimeProvider time, ILogger<AccountService> logger)
    {
        _users = users;
        _signIn = signIn;
        _students = students;
        _studentCreation = studentCreation;
        _time = time;
        _logger = logger;
    }

    public async Task<RegistrationResult> CreateAccount(string? email, string? password, StudentProfileInput profile) =>
        (await CreateAccountAndReturnUser(email, password, profile)).Result;

    public async Task<RegistrationResult> Register(string? email, string? password, StudentProfileInput profile)
    {
        var (result, user) = await CreateAccountAndReturnUser(email, password, profile);
        // Sign in only after the transaction has committed both records.
        if (result.Status == ResultsFromRegistration.Registered && user != null)
            await SignInWithSessionStart(user);
        return result;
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

        if (email.Length == 0)
            errors[AccountFields.Email] = AccountFields.EmailRequired;
        else if (email.Length > 256 || !new EmailAddressAttribute().IsValid(email))
            errors[AccountFields.Email] = AccountFields.EmailInvalid;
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

    public async Task<ResultsFromSignIn> SignIn(string? email, string? password)
    {
        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrEmpty(password))
            return ResultsFromSignIn.Failed;

        // An unknown email and a wrong password give the same result, so sign-in does not reveal which accounts exist.
        var user = await _users.FindByEmailAsync(email.Trim());
        if (user == null)
            return ResultsFromSignIn.Failed;

        /* lockoutOnFailure counts this failure. The fifth failure in a row locks sign-in for five minutes (Program.cs).
        CheckPasswordSignInAsync does not sign in, so the session claim can be added below. */
        var check = await _signIn.CheckPasswordSignInAsync(user, password, lockoutOnFailure: true);
        if (check.IsLockedOut)
            return ResultsFromSignIn.LockedOut;
        if (!check.Succeeded)
            return ResultsFromSignIn.Failed;

        if (await _students.FindStudentByUserId(user.Id) == null)
        {
            _logger.LogError("[AccountService] Account {UserId} has no Student profile. Sign-in was blocked.", user.Id);
            return ResultsFromSignIn.AccountUnavailable;
        }

        await SignInWithSessionStart(user);
        return ResultsFromSignIn.SignedIn;
    }

    public async Task SignOut(ClaimsPrincipal principal)
    {
        // A new security stamp makes every other cookie for this account fail its next check (AccountSession).
        var user = await _users.GetUserAsync(principal);
        if (user != null)
            await _users.UpdateSecurityStampAsync(user);
        await _signIn.SignOutAsync();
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

        // The new stamp already ends other sessions. This request's cookie is removed too, so the student signs in again.
        await _signIn.SignOutAsync();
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

    /* A session cookie (no Remember me) carrying the original sign-in time.
    AccountSession rejects it eight hours later, even though the security-stamp check renews the cookie. */
    private Task SignInWithSessionStart(IdentityUser user) =>
        _signIn.SignInWithClaimsAsync(user, isPersistent: false, [AccountSession.CreateSignedInClaim(_time.GetUtcNow())]);
}
