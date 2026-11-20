using System.Security.Claims;
using System.Threading.RateLimiting;
using Microsoft.AspNetCore.RateLimiting;

namespace RoomBooking.Helpers;

/* The limit on student suggestions under Invite students: 30 searches a minute for each signed-in account, with no queue.
   Counted per account rather than per IP address, because many students share the campus network.
   Above the limit the request gets 429 and the menu stays closed; the field still takes a full email. */
public static class InviteSuggestionLimits
{
    public const string Policy = "invite-suggestions";

    private const int PermitLimit = 30;
    private static readonly TimeSpan Window = TimeSpan.FromMinutes(1);

    public static void Configure(RateLimiterOptions options) =>
        options.AddPolicy(Policy, httpContext => RateLimitPartition.GetFixedWindowLimiter(
            //Signed-out requests share one partition. The action answers them with 401 anyway.
            httpContext.User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "signed-out",
            _ => new FixedWindowRateLimiterOptions
            {
                PermitLimit = PermitLimit,
                Window = Window,
                QueueLimit = 0,
                AutoReplenishment = true
            }));
}
