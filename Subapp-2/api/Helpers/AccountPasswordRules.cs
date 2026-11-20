using Microsoft.AspNetCore.Identity;

namespace RoomBooking.Helpers;

/* Password rules for registration, password changes and demo seeding.
Identity checks the minimum length; AccountPasswordValidator adds the maximum length and the common-password list.
No particular character mix is required, and spaces and Unicode are allowed. */
public static class AccountPasswordRules
{
    public const int MinLength = 15;
    public const int MaxLength = 128;

    // Error codes returned to AccountService, which turns them into the field messages shown in the forms.
    public const string TooLongCode = "PasswordTooLong";
    public const string TooCommonCode = "PasswordTooCommon";
}

/* The local copy of the SecLists common-password list (Data/README.md has its source and version).
Loaded once at startup and shared by every request.
A missing file stops startup rather than silently skipping the check. */
public class CommonPasswordList
{
    private readonly HashSet<string> _passwords;

    public CommonPasswordList(string path)
    {
        // Ordinal comparison: the check uses the password exactly as entered, without trimming or changing case.
        _passwords = new HashSet<string>(File.ReadLines(path).Where(line => line.Length > 0), StringComparer.Ordinal);
    }

    public bool Contains(string password) => _passwords.Contains(password);
}

/* Runs after Identity's own password validator, on every password Identity hashes.
Registration, password changes and seeded demo accounts all use the same rules. */
public class AccountPasswordValidator : IPasswordValidator<IdentityUser>
{
    private readonly CommonPasswordList _commonPasswords;

    public AccountPasswordValidator(CommonPasswordList commonPasswords)
    {
        _commonPasswords = commonPasswords;
    }

    public Task<IdentityResult> ValidateAsync(UserManager<IdentityUser> manager, IdentityUser user, string? password)
    {
        var errors = new List<IdentityError>();
        password ??= string.Empty;

        if (password.Length > AccountPasswordRules.MaxLength)
            errors.Add(new IdentityError { Code = AccountPasswordRules.TooLongCode, Description = "Use 15–128 characters." });

        if (_commonPasswords.Contains(password))
            errors.Add(new IdentityError { Code = AccountPasswordRules.TooCommonCode, Description = "This password is too common. Choose a less common one." });

        return Task.FromResult(errors.Count == 0 ? IdentityResult.Success : IdentityResult.Failed([.. errors]));
    }
}
