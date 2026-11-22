using System.Security.Claims;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using RoomBooking.DAL;

namespace RoomBooking.Helpers;

/* The check behind every signed-in request (spec 02). Program.cs connects it to the JWT handler, which has already
checked the token's signature, issuer, audience and 8-hour expiry. This rejects the token, so the request counts as
signed out and a protected endpoint answers 401, when:
- the account no longer exists, because it was deleted
- the security stamp has changed since the token was made, after a sign-out or password change on any device
- the account has no Student profile */
public static class AccountSession
{
    public static async Task ValidateToken(TokenValidatedContext context)
    {
        var services = context.HttpContext.RequestServices;
        var users = services.GetRequiredService<UserManager<IdentityUser>>();

        // The account from the token's account-id claim.
        var principal = context.Principal;
        var user = principal == null ? null : await users.GetUserAsync(principal);
        if (principal == null || user == null)
        {
            context.Fail("The account no longer exists.");
            return;
        }

        // Sign-out and password changes give the account a new stamp, which ends every token made before.
        var tokenStamp = principal.FindFirstValue(users.Options.ClaimsIdentity.SecurityStampClaimType);
        if (tokenStamp != await users.GetSecurityStampAsync(user))
        {
            context.Fail("The token was ended by a sign-out or password change.");
            return;
        }

        /* Every account should have a Student profile, because registration saves both together.
        A missing link is an integration fault: reject the token and log it for the team. */
        var students = services.GetRequiredService<IStudentRepository>();
        if (await students.FindStudentByUserId(user.Id) == null)
        {
            services.GetRequiredService<ILoggerFactory>().CreateLogger(typeof(AccountSession))
                .LogError("[AccountSession] Signed-in account {UserId} has no Student profile. The token was rejected.", user.Id);
            context.Fail("The account has no Student profile.");
        }
    }
}
