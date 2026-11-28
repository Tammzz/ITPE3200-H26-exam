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
    private readonly IParticipationService _participation; // The Invitations section.
    private readonly UserManager<IdentityUser> _users;
    private readonly ILogger<HomeController> _logger; // For the QA & Reliability owner's log calls (spec 03, Error hand-off).

    public HomeController(IBookingRepository bookingRepository, ICurrentStudentService currentStudent,
        IStudentProfileService profiles, IAccountService accounts, IParticipationService participation,
        UserManager<IdentityUser> users, ILogger<HomeController> logger)
    {
        _participation = participation;
        _bookingRepository = bookingRepository;
        _currentStudent = currentStudent;
        _profiles = profiles;
        _accounts = accounts;
        _users = users;
        _logger = logger;
    }

    /* Dashboard (Figma Account / dashboard and registered, Join a room / dashboard-*): the signed-in student's greeting,
       Book a room and Join a room, the next booking, then the soonest invitation with Invitations (n).
       decline={bookingId} shows the "Decline invitation?" dialog over the page for one of the student's invitations
       (Figma Join a room / dashboard-decline-confirm).
       Guests get the landing page (Figma Account / landing) at the same address, with no redirect, so a student
       whose session has ended lands there too. */
    public async Task<IActionResult> Index(int? decline)
    {
        if (User.Identity?.IsAuthenticated != true) return View("Landing");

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

        // Invitations the student can still answer, soonest first. Expired ones are already left out.
        var invitations = studentId is int sid
            ? (await _participation.GetActiveInvitations(sid, DateTime.UtcNow)).ToList()
            : [];
        string DeclineHref(int bookingId) => Url.Action(nameof(Index), new { decline = bookingId })!;
        var nextInvitation = invitations.FirstOrDefault();

        // The dialog only opens for one of the student's invitations; any other id shows the Dashboard without it.
        var declining = decline is int declineId ? invitations.FirstOrDefault(i => i.BookingId == declineId) : null;
        var keepHref = declining == null ? null : Url.Action(nameof(Index)) + $"#decline-{declining.BookingId}";
        if (declining != null) ViewData["ModalOpen"] = true;

        var registered = TempData[RegisteredKey] is true;
        return View(new DashboardViewModel(profile.Name, nextCard, upcoming.Count)
        {
            Banner = registered ? new BannerModel(BannerType.Information, AccountMessages.Registered) : null,
            NextInvitation = nextInvitation == null ? null
                : InvitationDisplay.ToCard(nextInvitation,
                    Url.Action("Preview", "Invitations", new { bookingId = nextInvitation.BookingId, from = "dashboard" })!,
                    DeclineHref(nextInvitation.BookingId), headingLevel: 3),
            InvitationCount = invitations.Count,
            // Under the dialog the toast is left unread, so it is not used up where nobody can see or hear it.
            Toast = declining == null ? TempData["Toast"] as string : null,
            Dialog = declining == null ? null
                : InvitationDisplay.DeclineDialog(declining.Booking,
                    Url.Action("Decline", "Invitations", new { bookingId = declining.BookingId, from = "dashboard" })!, keepHref!),
            CloseHref = keepHref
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
