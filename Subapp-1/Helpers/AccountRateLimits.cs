using System.Globalization;
using System.Threading.RateLimiting;
using Microsoft.AspNetCore.RateLimiting;

namespace RoomBooking.Helpers;

/* Submission limits for sign-in and registration: three POSTs per IP address in a fixed one-minute window,
counted separately for each form, with no queue.
Every submission counts, including valid, invalid and successful ones, because the limiter runs before MVC reads the form.
Students behind one shared IP address share the limit. */
public static class AccountRateLimits
{
    public const string SignIn = "sign-in";
    public const string Register = "register";

    private const int PermitLimit = 3;
    private static readonly TimeSpan Window = TimeSpan.FromMinutes(1);

    public static void Configure(RateLimiterOptions options)
    {
        AddPerIpPolicy(options, SignIn);
        AddPerIpPolicy(options, Register);

        /* 429 with no body: the status-code page then shows the "Too many attempts" message.
        Retry-After tells the browser when the window resets. */
        options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
        options.OnRejected = (context, _) =>
        {
            if (context.Lease.TryGetMetadata(MetadataName.RetryAfter, out var retryAfter))
                context.HttpContext.Response.Headers.RetryAfter =
                    Math.Ceiling(retryAfter.TotalSeconds).ToString(CultureInfo.InvariantCulture);
            return ValueTask.CompletedTask;
        };
    }

    // Each policy has its own limiter, so sign-in and registration keep separate counts for the same IP.
    private static void AddPerIpPolicy(RateLimiterOptions options, string policyName) =>
        options.AddPolicy(policyName, httpContext => RateLimitPartition.GetFixedWindowLimiter(
            httpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown",
            _ => new FixedWindowRateLimiterOptions
            {
                PermitLimit = PermitLimit,
                Window = Window,
                QueueLimit = 0,
                AutoReplenishment = true
            }));
}
