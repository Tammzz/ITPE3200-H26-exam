using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using RoomBooking.DAL;
using RoomBooking.Helpers;
using RoomBooking.Models;
using RoomBooking.Service;
using RoomBooking.ViewModels;

namespace RoomBooking.Controllers;

public class HomeController : Controller
{
    // Set by registration, so the Dashboard opens once with "Account created. You are signed in."
    public const string RegisteredKey = "Registered";

    private readonly IBookingRepository _bookingRepository;
    private readonly ICurrentStudentService _currentStudent;
    private readonly IStudentProfileService _profiles;
    private readonly IAccountService _accounts;
    private readonly UserManager<IdentityUser> _users;
    private readonly ILogger<HomeController> _logger; // For the QA & Reliability owner's log calls (spec 03, Error hand-off).

    public HomeController(IBookingRepository bookingRepository, ICurrentStudentService currentStudent,
        IStudentProfileService profiles, IAccountService accounts, UserManager<IdentityUser> users, ILogger<HomeController> logger)
    {
        _bookingRepository = bookingRepository;
        _currentStudent = currentStudent;
        _profiles = profiles;
        _accounts = accounts;
        _users = users;
        _logger = logger;
    }

    // Dashboard (screens 00 and 00b): the signed-in student's greeting, next booking and number of upcoming ones.
    // Guests are sent to Sign in, which comes back here.
    [Authorize]
    public async Task<IActionResult> Index()
    {
        // The greeting uses the profile name. An account without a profile is signed out, as on My profile.
        var userId = _users.GetUserId(User)!;
        var profile = await _profiles.GetProfile(userId);
        if (profile == null)
        {
            _logger.LogError("[HomeController] Account {UserId} has no Student profile. The request was signed out.", userId);
            await _accounts.SignOut(User);
            return RedirectToAction("Unavailable", "Account");
        }

        // GetBookings returns Upcoming soonest first (ordered by StartUtc), so the first one is the next booking.
        var studentId = await _currentStudent.GetStudentId(User);
        List<Booking> upcoming = studentId is int id
            ? (await _bookingRepository.GetBookings(new BookingListQuery { StudentId = id, Tab = BookingTab.Upcoming })).ToList()
            : [];

        var next = upcoming.FirstOrDefault();

        // View booking opens Booking details. The card title is an h3, under the page's "Next booking" h2.
        var nextCard = next == null
            ? null
            : BookingDisplay.ToCard(next, Url.Action("Details", "Bookings", new { id = next.BookingId, from = "dashboard" })!, headingLevel: 3);

        var registered = TempData[RegisteredKey] is true;
        return View(new DashboardViewModel(profile.Name, nextCard, upcoming.Count)
        {
            Banner = registered ? new BannerModel(BannerType.Information, AccountMessages.Registered) : null
        });
    }

    // Something went wrong (screen 14), at /Home/Error. UseExceptionHandler runs a failed request again here.
    // It keeps the original HTTP method, so the action has no [HttpGet]: a failed POST must reach it too.
    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        // Log once at the exception, where middleware exposes the original failure and request path.
        var exceptionFeature = HttpContext.Features.Get<IExceptionHandlerPathFeature>();
        if (exceptionFeature?.Error is Exception exception)
        {
            _logger.LogError(exception, "Unhandled exception for {RequestMethod} {OriginalPath}",
                Request.Method, exceptionFeature.Path);
        }

        return ErrorPage();
    }

    // The page for an error status that arrives without a page of its own, at /Home/StatusPage?code=404.
    // UseStatusCodePagesWithReExecute sends the status here (spec 03, Error hand-off). 404 shows Page not
    // found (screen 13); any other error status shows Something went wrong. No [HttpGet], as on Error.
    // The code is read from the query only, so a field in a failed form post can never replace it.
    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult StatusPage([FromQuery] int code)
    {
        // A visit without an error status (the address typed by hand) is itself a page that doesn't exist.
        if (code is < 400 or > 599) code = StatusCodes.Status404NotFound;

        // The middleware keeps the original status; setting it here as well gives a direct visit the same answer.
        Response.StatusCode = code;
        // Only middleware re-execution has the original request details; avoid logging the error-page URL instead.
        if (HttpContext.Features.Get<IStatusCodeReExecuteFeature>() is { } statusFeature)
        {
            // Keep status, method and original path structured; severity distinguishes server and client failures.
            const string message = "Request returned HTTP {StatusCode} for {RequestMethod} {OriginalPath}";
            if (code >= StatusCodes.Status500InternalServerError)
            {
                _logger.LogError(message, code, Request.Method, statusFeature.OriginalPath);
            }
            else if (code >= StatusCodes.Status400BadRequest && code != StatusCodes.Status404NotFound)
            {
                _logger.LogWarning(message, code, Request.Method, statusFeature.OriginalPath);
            }
            else
            {
                _logger.LogInformation(message, code, Request.Method, statusFeature.OriginalPath);
            }
        }

        return code switch
        {
            StatusCodes.Status404NotFound => View("NotFound"),
            StatusCodes.Status403Forbidden => View("AccessDenied"),
            StatusCodes.Status429TooManyRequests when LimitedAccountForm() is IActionResult form => form,
            _ => ErrorPage()
        };
    }

    /* The rate limiter refuses the fourth sign-in or registration post in a minute before MVC runs, so the
       refusal arrives here. The form is shown again, still with status 429, with the limit banner and the entries
       that were sent (never the password). The limiter has not read the form, so it can still be read here.
       Null for any other address, which then gets the general error page. */
    private IActionResult? LimitedAccountForm()
    {
        var path = HttpContext.Features.Get<IStatusCodeReExecuteFeature>()?.OriginalPath;
        if (path == null || !Request.HasFormContentType) return null;

        var form = Request.Form;
        string? returnUrl = Url.IsLocalUrl(form["returnUrl"]) ? form["returnUrl"].ToString() : null;
        var banner = new BannerModel(BannerType.Error, AccountMessages.TooManyAttempts);

        if (path.Equals("/Account/Login", StringComparison.OrdinalIgnoreCase))
        {
            return View("~/Views/Account/Login.cshtml", new LoginViewModel
            {
                Input = new LoginInput { Email = form["Input.Email"] },
                ReturnUrl = returnUrl,
                Banner = banner
            });
        }

        if (path.Equals("/Account/Register", StringComparison.OrdinalIgnoreCase))
        {
            return View("~/Views/Account/Register.cshtml", new RegisterViewModel
            {
                Input = new RegisterInput
                {
                    Name = form["Input.Name"],
                    Email = form["Input.Email"],
                    Programme = form["Input.Programme"],
                    GraduationYear = int.TryParse(form["Input.GraduationYear"], out var year) ? year : null
                },
                ReturnUrl = returnUrl,
                Banner = banner
            });
        }

        return null;
    }

    // The Something went wrong view with its "Try again" address: the page the student came from when it is
    // a page on this site, otherwise My bookings (ReturnAddress).
    private IActionResult ErrorPage()
    {
        // The exception handler has already set 500 and an error status keeps its own code. Only a direct
        // visit to /Home/Error arrives without one; it answers 500 instead of 200.
        if (Response.StatusCode < 400) Response.StatusCode = StatusCodes.Status500InternalServerError;

        var tryAgain = ReturnAddress.FromReferrer(Request.Headers.Referer, Request.Scheme, Request.Host.Value ?? "",
            fallback: Url.Action("Index", "Bookings")!);

        /* Re-execution keeps the original method, so a POST here is a failed form post. A server error (5xx)
           may have happened after the change was saved, for example while redirecting to the next page.
           A refused request (4xx, such as a failed antiforgery check) never reached the save. */
        var changeMayHaveSaved = !HttpMethods.IsGet(Request.Method) && !HttpMethods.IsHead(Request.Method)
            && Response.StatusCode >= StatusCodes.Status500InternalServerError;
        return View("Error", new ErrorPageModel(tryAgain, changeMayHaveSaved));
    }
}
