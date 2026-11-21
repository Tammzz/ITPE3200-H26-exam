using System.Security.Claims;

namespace RoomBooking.Service;

/* Account operations. Identity stores the credentials; the Student profile is saved alongside it.
Controllers pass form values and the signed-in principal. They never pass a Student ID or account ID from a form. */
public interface IAccountService
{
    // Creates the Identity account and Student profile in one transaction, without signing in. Used by registration and demo seeding.
    Task<RegistrationResult> CreateAccount(string? email, string? password, StudentProfileInput profile);

    // CreateAccount, then signs in once both records are saved.
    Task<RegistrationResult> Register(string? email, string? password, StudentProfileInput profile);

    Task<ResultsFromSignIn> SignIn(string? email, string? password);

    // Changes the security stamp before removing the cookie, so the account is signed out on every device.
    Task SignOut(ClaimsPrincipal principal);

    // On success Identity changes the security stamp and this request is signed out too. The student signs in again.
    Task<PasswordChangeResult> ChangePassword(ClaimsPrincipal principal, string? currentPassword, string? newPassword);
}
