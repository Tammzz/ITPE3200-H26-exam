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
    bool EmailAlreadyRegistered = false);

public enum ResultsFromSignIn
{
    SignedIn,
    Failed,            // Unknown email or wrong password. The form shows one generic message for both
    LockedOut,         // Five failed attempts. Identity blocks sign-in for five minutes
    AccountUnavailable // The account has no Student profile. Not signed in, and the fault is logged
}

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
