using System.Globalization;
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using RoomBooking.DAL;

namespace RoomBooking.Helpers;

/* Server-side checks for the sign-in cookie. Program.cs connects them to Identity's cookie.
On every request with a sign-in cookie, the cookie is rejected when:
- eight hours have passed since sign-in
- the security stamp has changed (logout, password change or account deletion on any device)
- the account has no Student profile */
public static class AccountSession
{
    public static readonly TimeSpan MaxAge = TimeSpan.FromHours(8);

    // The original sign-in time, in Unix seconds. Added once at sign-in and copied whenever Identity rebuilds the claims.
    public const string SignedInClaimType = "signed_in_utc";

    public static Claim CreateSignedInClaim(DateTimeOffset now) =>
        new(SignedInClaimType, now.ToUnixTimeSeconds().ToString(CultureInfo.InvariantCulture));

    // A missing or unreadable sign-in time counts as expired, so an old cookie without the claim cannot stay valid.
    public static bool HasExpired(ClaimsPrincipal principal, DateTimeOffset now)
    {
        var value = principal.FindFirst(SignedInClaimType)?.Value;
        if (!long.TryParse(value, NumberStyles.None, CultureInfo.InvariantCulture, out var seconds)) return true;
        return now - DateTimeOffset.FromUnixTimeSeconds(seconds) >= MaxAge;
    }

    /* The security-stamp check rebuilds the user's claims from the database on each request.
    The sign-in time is not stored there, so it is copied from the old cookie.
    Without this, every request would restart the eight hours. */
    public static Task KeepSignInTime(SecurityStampRefreshingPrincipalContext context)
    {
        var claim = context.CurrentPrincipal?.FindFirst(SignedInClaimType);
        if (claim != null && context.NewPrincipal?.Identity is ClaimsIdentity identity && !identity.HasClaim(c => c.Type == SignedInClaimType))
            identity.AddClaim(new Claim(SignedInClaimType, claim.Value));
        return Task.CompletedTask;
    }

    // Replaces Identity's default cookie check. Runs before MVC, so a rejected cookie makes the request anonymous.
    public static async Task ValidatePrincipal(CookieValidatePrincipalContext context)
    {
        var services = context.HttpContext.RequestServices;
        var now = (services.GetService<TimeProvider>() ?? TimeProvider.System).GetUtcNow();

        if (context.Principal == null || HasExpired(context.Principal, now))
        {
            await Reject(context);
            return;
        }

        // Identity compares the cookie's security stamp with the database and signs out on a mismatch.
        await SecurityStampValidator.ValidatePrincipalAsync(context);
        if (context.Principal == null) return;

        /* Every account should have a Student profile, because registration saves both together.
        A missing link is an integration fault: block access, sign out and log it for the team. */
        var userId = services.GetRequiredService<UserManager<IdentityUser>>().GetUserId(context.Principal);
        var students = services.GetRequiredService<IStudentRepository>();
        if (userId == null || await students.FindStudentByUserId(userId) == null)
        {
            services.GetRequiredService<ILoggerFactory>().CreateLogger(typeof(AccountSession))
                .LogError("[AccountSession] Signed-in account {UserId} has no Student profile. The session was ended.", userId);
            await Reject(context);
        }
    }

    private static async Task Reject(CookieValidatePrincipalContext context)
    {
        context.RejectPrincipal();
        await context.HttpContext.SignOutAsync(IdentityConstants.ApplicationScheme);
    }
}
