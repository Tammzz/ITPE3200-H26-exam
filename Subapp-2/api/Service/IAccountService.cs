using System.Security.Claims;

namespace RoomBooking.Service;

/* Account operations. Identity stores the credentials; the Student profile is saved alongside it.
Controllers pass request values and the signed-in principal. They never pass a Student ID or account ID from a request. */
public interface IAccountService
{
    // Creates the Identity account and Student profile in one transaction, without signing in. Used by registration and demo seeding.
    Task<RegistrationResult> CreateAccount(string? email, string? password, StudentProfileInput profile);

    // CreateAccount, then creates a sign-in token once both records are saved.
    Task<RegistrationResult> Register(string? email, string? password, StudentProfileInput profile);

    // Checks the password, with the lockout, and creates a sign-in token.
    Task<SignInOutcome> SignIn(string? email, string? password);

    // Changes the security stamp, so every token for the account stops working, on every device.
    Task SignOut(ClaimsPrincipal principal);

    // On success Identity changes the security stamp, so every token for the account stops working, this one included.
    // The student signs in again.
    Task<PasswordChangeResult> ChangePassword(ClaimsPrincipal principal, string? currentPassword, string? newPassword);
}
