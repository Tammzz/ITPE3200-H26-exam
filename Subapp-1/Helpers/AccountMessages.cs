using RoomBooking.Service;

namespace RoomBooking.Helpers;

/* Banner and toast wording for the account and profile pages, from the adopted Figma masters.
Field messages stay in AccountFields and StudentProfileValidator, which the services use.
The banner sums up what went wrong, so the wording depends on which fields failed. */
public static class AccountMessages
{
    public const string SignInFailed = "We could not sign you in. Check your email and password, then try again.";
    public const string SignInLocked = "Unable to sign in. Try again in five minutes.";
    public const string TooManyAttempts = "Too many attempts. Wait a minute, then try again.";
    public const string PasswordChanged = "Password changed. Sign in again.";
    public const string AccountDeleted = "Your account was deleted.";

    public const string RegistrationFailed = "Your account was not created. Try again.";
    public const string Registered = "Account created. You are signed in.";

    public const string ProfileSaved = "Your profile changes have been saved.";
    public const string ProfileNotSaved = "Your changes were not saved. Check the highlighted field.";

    // The deletion blockers. "My bookings" becomes a link inside the sentence.
    public const string MyBookings = "My bookings";
    public const string DeleteBlockedCheckedIn = "You can’t delete your account yet. You’re checked in to a booking. Check out in My bookings first.";
    public const string DeleteBlockedOrganiser = "You can’t delete your account yet. You organise a booking that hasn’t ended. Cancel or end it in My bookings first.";

    private const string CheckField = "Check the highlighted field and try again.";
    private const string CompleteRequired = "Complete the required fields below.";

    // The messages that mean "this field was left empty". Programme has one message for empty and unknown values.
    private static readonly HashSet<string> RequiredMessages =
    [
        "Enter your name.", AccountFields.EmailRequired, AccountFields.PasswordRequired, "Choose your programme.",
        AccountFields.CurrentPasswordRequired, AccountFields.NewPasswordRequired, AccountFields.SignInPasswordRequired
    ];

    // Sign in before the account is checked: only empty fields, or an email that is not valid (with or without them).
    public static string SignInFieldsBanner(IReadOnlyDictionary<string, string> errors) =>
        errors.Values.All(RequiredMessages.Contains) ? CompleteRequired : CheckField;

    // Registration: required fields left empty, a password problem on its own, or anything else.
    public static string RegistrationBanner(IReadOnlyDictionary<string, string> errors, bool emailRegistered)
    {
        if (emailRegistered) return CheckField;
        if (errors.Values.All(RequiredMessages.Contains)) return CompleteRequired;
        if (errors.Count == 1 && errors.TryGetValue(AccountFields.Password, out var password))
            return password == AccountFields.PasswordCommon ? "Choose a different password." : "Check your password and try again.";
        return CheckField;
    }

    // Password change: a missing field comes first, then a common new password, then any other new-password problem.
    public static string PasswordChangeBanner(IReadOnlyDictionary<string, string> errors)
    {
        if (errors.Values.Any(RequiredMessages.Contains)) return "Enter your current password and a new password.";
        if (errors.TryGetValue(AccountFields.NewPassword, out var newPassword) && newPassword == AccountFields.PasswordCommon)
            return "Your password was not changed. Choose a different password.";
        return "Your password was not changed. Check the new password.";
    }

    public const string WrongCurrentPassword = "Your password was not changed. Check your current password and try again.";
}
