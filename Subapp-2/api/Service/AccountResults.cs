using System.ComponentModel.DataAnnotations;

namespace RoomBooking.Service;

/* Field keys and messages shared by AccountService and the account forms.
The keys match the form input properties, so each error appears beside its field. */
public static class AccountFields
{
    public const string Email = "Email";
    public const string Password = "Password";
    public const string CurrentPassword = "CurrentPassword";
    public const string NewPassword = "NewPassword";

    public const string EmailRequired = "Enter your email address.";
    public const string EmailInvalid = "Enter a valid email address.";
    /* Registration says when an email is already in use, so account existence is not hidden (team decision).
    The form adds a Sign in link beside this message. */
    public const string EmailRegistered = "This email is already registered. Sign in or use another email.";
    public const string PasswordRequired = "Enter a password.";
    public const string PasswordLength = "Use 15–128 characters.";
    public const string PasswordCommon = "This password is too common. Choose a less common one.";
    public const string CurrentPasswordRequired = "Enter your current password.";
    public const string NewPasswordRequired = "Enter a new password.";
    // Sign in asks for the password the student already has, so it does not use the registration wording.
    public const string SignInPasswordRequired = "Enter your password.";

    /* The email format rule shared by registration and sign-in: required, at most 256 characters (Identity's
    username limit) and a valid address. Returns the message for the Email field, or null when the email is usable.
    The caller trims the email first. */
    public static string? EmailFormatError(string email) =>
        email.Length == 0 ? EmailRequired
        : email.Length > 256 || !new EmailAddressAttribute().IsValid(email) ? EmailInvalid
        : null;
}

public enum ResultsFromRegistration
{
    Registered,
    InvalidFields, // FieldErrors holds the messages. Nothing was saved
    Failed         // An unexpected Identity or profile error. Both saves were rolled back
}

public record RegistrationResult(
    ResultsFromRegistration Status,
    IReadOnlyDictionary<string, string>? FieldErrors = null,
    bool EmailAlreadyRegistered = false,
    AccessToken? Token = null); // Set by Register once both records are saved. CreateAccount (demo seeding) leaves it empty

public enum ResultsFromSignIn
{
    SignedIn,
    Failed,            // Unknown email or wrong password. The form shows one generic message for both
    LockedOut,         // Five failed attempts. Identity blocks sign-in for five minutes
    AccountUnavailable // The account has no Student profile. Not signed in, and the fault is logged
}

// The sign-in result, with the token when it succeeded. (The name SignInResult is already Identity's own type.)
public record SignInOutcome(ResultsFromSignIn Status, AccessToken? Token = null);

// A sign-in token. The client sends it as "Authorization: Bearer <Token>" until ExpiresUtc.
public record AccessToken(string Token, DateTime ExpiresUtc);

public enum ResultsFromPasswordChange
{
    Changed,              // Every session, including this one, is signed out
    InvalidFields,        // Missing fields or a new password that breaks the rules
    WrongCurrentPassword,
    AccountNotFound,
    Failed
}

public record PasswordChangeResult(
    ResultsFromPasswordChange Status,
    IReadOnlyDictionary<string, string>? FieldErrors = null);
