using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RoomBooking.DAL;
using RoomBooking.Helpers;
using RoomBooking.Models;
using RoomBooking.Service;
using RoomBooking.ViewModels;

namespace RoomBooking.Controllers;

/* The invitation preview, Accept invitation and Decline invitation. Only the invited student sees the preview:
   the participation service looks the invitation up by the signed-in student, so nobody can answer someone else's.
   from says where the preview was opened: "dashboard", "activities" (Join a room) or the My bookings Invitations tab
   (anything else). The back link, the last button, the highlighted header item and where Decline returns follow it. */
[Authorize]
[ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
public class InvitationsController : Controller
{
    private readonly IActivityDiscoveryService _discovery;
    private readonly IParticipationService _participation;
    private readonly ICurrentStudentService _currentStudent;
    private readonly IAccountService _accounts;
    private readonly IBookingRepository _bookings; // The booking with its organiser, for the dialog and the expired banner.
    private readonly IParticipantRepository _participants; // The seat count on an expired invitation, which the preview no longer shows.
    private readonly ILogger<InvitationsController> _logger; // Warning lines for refused requests: ids and result names only.

    public InvitationsController(IActivityDiscoveryService discovery, IParticipationService participation,
        ICurrentStudentService currentStudent, IAccountService accounts, IBookingRepository bookings,
        IParticipantRepository participants, ILogger<InvitationsController> logger)
    {
        _discovery = discovery;
        _participation = participation;
        _currentStudent = currentStudent;
        _accounts = accounts;
        _bookings = bookings;
        _participants = participants;
        _logger = logger;
    }

    /* The invitation preview (Figma Join a room / invitation-preview, invited, invitation-preview-study): the activity
       as on the activity preview, with "Your seat is reserved …", Accept invitation and Decline invitation.
       decline=true shows the "Decline invitation?" dialog over it (Figma decline-confirm); it has its own address,
       so it works without JavaScript and Back closes it. A student who has already accepted goes to the booking page.
       A booking that is hidden, or an invitation that has run out or been answered, is Page not found. */
    [HttpGet("Invitations/{bookingId:int}")]
    public async Task<IActionResult> Preview(int bookingId, string? from, bool decline = false)
    {
        if (await _currentStudent.GetStudentId(User) is not int studentId) return await MissingStudent();
        var origin = Origin(from);

        var result = await _discovery.GetActivityPreview(bookingId, studentId, DateTime.UtcNow);
        if (result == null) return InvitationNotFound(bookingId, origin);
        if (!result.IsOpen) return await ClosedPage(bookingId, origin);
        switch (result.StudentStatus)
        {
            case ParticipantStatus.Joined or ParticipantStatus.CheckedOut:
                return Redirect(DetailsHref(bookingId, origin));
            case null:
                // No invitation (any more), yet the student may see the booking, so it is Public: it can still be joined from its own preview.
                return RedirectToAction("Preview", "Activities", new { id = bookingId });
        }

        var page = InvitationPage(result.Preview, origin);
        if (decline)
        {
            var booking = await _bookings.FindBookingWithOrganiser(bookingId);
            if (booking == null) return InvitationNotFound(bookingId, origin);
            ViewData["ModalOpen"] = true;
            var keepHref = PreviewHref(bookingId, origin) + "#decline-invitation";
            page = page with
            {
                Dialog = InvitationDisplay.DeclineDialog(booking, DeclinePostHref(bookingId, origin), keepHref),
                CloseHref = keepHref
            };
        }
        return View("ActivityPreview", page);
    }

    /* Accept invitation. The service checks the invitation, its expiry, the ending and an overlapping membership in
       one transaction. Accepted opens the booking page with "You accepted the invitation to …" (Post/Redirect/Get).
       An overlap or an expired invitation shows the preview again with its banner (409). */
    [HttpPost("Invitations/Accept/{bookingId:int}"), ValidateAntiForgeryToken]
    public async Task<IActionResult> Accept(int bookingId, string? from)
    {
        if (await _currentStudent.GetStudentId(User) is not int studentId) return await MissingStudent();
        var origin = Origin(from);

        var result = await _participation.TryAcceptInvitation(bookingId, studentId, DateTime.UtcNow);
        const string refused = "[InvitationsController] Accept refused with the result {Result} for the BookingId {BookingId}";
        switch (result)
        {
            case ResultsFromParticipation.Accepted:
                var title = (await _bookings.FindBookingById(bookingId))?.Title ?? "";
                TempData[ActivitiesController.NoticeKey] = $"You accepted the invitation to {title}.";
                return Redirect(DetailsHref(bookingId, origin));
            case ResultsFromParticipation.AlreadyMember:
                TempData[ActivitiesController.NoticeKey] = "You have already joined this activity.";
                return Redirect(DetailsHref(bookingId, origin));
            case ResultsFromParticipation.Conflict:
                _logger.LogWarning(refused, result, bookingId);
                return await RefusedPreview(bookingId, studentId, origin);
            case ResultsFromParticipation.InvitationExpired:
                _logger.LogWarning(refused, result, bookingId);
                return await ExpiredPage(bookingId, origin);
            case ResultsFromParticipation.BookingClosed:
                _logger.LogWarning(refused, result, bookingId);
                Response.StatusCode = StatusCodes.Status409Conflict;
                return await ClosedPage(bookingId, origin);
            case ResultsFromParticipation.InvitationNotFound:
            case ResultsFromParticipation.BookingNotFound:
                return InvitationNotFound(bookingId, origin);
            default:
                throw new InvalidOperationException("Unexpected accept result.");
        }
    }

    /* Decline invitation, from the dialog over the preview, the Dashboard or the My bookings Invitations tab.
       The invitation is removed, which frees its seat and lets the organiser invite again. Declined goes back to
       where the dialog was opened, with the "Invitation declined" toast (Post/Redirect/Get). An invitation that had
       already expired is removed too, and the preview says so (409), so the student is not told it was declined. */
    [HttpPost("Invitations/Decline/{bookingId:int}"), ValidateAntiForgeryToken]
    public async Task<IActionResult> Decline(int bookingId, string? from)
    {
        if (await _currentStudent.GetStudentId(User) is not int studentId) return await MissingStudent();
        var origin = Origin(from);

        var result = await _participation.TryDeclineInvitation(bookingId, studentId, DateTime.UtcNow);
        const string refused = "[InvitationsController] Decline refused with the result {Result} for the BookingId {BookingId}";
        switch (result)
        {
            case ResultsFromParticipation.Declined:
                TempData["Toast"] = InvitationDisplay.Declined;
                return LocalRedirect(origin.ListHref);
            case ResultsFromParticipation.AlreadyMember:
                return Redirect(DetailsHref(bookingId, origin));
            case ResultsFromParticipation.InvitationExpired:
                _logger.LogWarning(refused, result, bookingId);
                return await ExpiredPage(bookingId, origin);
            case ResultsFromParticipation.BookingClosed:
                _logger.LogWarning(refused, result, bookingId);
                Response.StatusCode = StatusCodes.Status409Conflict;
                return await ClosedPage(bookingId, origin);
            case ResultsFromParticipation.InvitationNotFound:
            case ResultsFromParticipation.BookingNotFound:
                return InvitationNotFound(bookingId, origin);
            default:
                throw new InvalidOperationException("Unexpected decline result.");
        }
    }

    // Where the preview was opened: the back link, the last button, the list Decline returns to and the header item.
    private sealed record PageOrigin(string? From, BackLinkModel Back, string ButtonLabel, string ListHref, string ActiveNav);

    private PageOrigin Origin(string? from)
    {
        var origin = from switch
        {
            "dashboard" => new PageOrigin("dashboard", new BackLinkModel("Dashboard", Url.Action("Index", "Home")!),
                "Back to dashboard", Url.Action("Index", "Home")!, "Home"),
            "activities" => new PageOrigin("activities", new BackLinkModel("Join a room", Url.Action("Index", "Activities")!),
                "Back to activities", Url.Action("Index", "Activities")!, "Activities"),
            _ => new PageOrigin(null, new BackLinkModel("My bookings", InvitationsTabHref),
                "Back to My bookings", InvitationsTabHref, "Bookings")
        };
        ViewData["ActiveNav"] = origin.ActiveNav;
        return origin;
    }

    private string InvitationsTabHref => Url.Action("Index", "Bookings", new { tab = "invitations" })!;

    private ActivityPreviewPageModel InvitationPage(ActivityPreview preview, PageOrigin origin) =>
        new("Invitation preview", origin.Back, ActivitySearchBuilder.PreviewRows(preview))
        {
            Banner = new BannerModel(BannerType.Information, "Your seat is reserved, but you must accept before getting member access."),
            PostHref = Url.Action(nameof(Accept), new { bookingId = preview.BookingId, from = origin.From }),
            PostLabel = "Accept invitation",
            PendingLabel = "Accepting…",
            DeclineHref = Url.Action(nameof(Preview), new { bookingId = preview.BookingId, from = origin.From, decline = true }),
            BackButtonLabel = origin.ButtonLabel,
            BackButtonHref = origin.ListHref
        };

    // The preview again after an overlap (Figma Join a room / invite-overlap), with Accept and Decline still there (409).
    private async Task<IActionResult> RefusedPreview(int bookingId, int studentId, PageOrigin origin)
    {
        var result = await _discovery.GetActivityPreview(bookingId, studentId, DateTime.UtcNow);
        if (result == null || result.StudentStatus != ParticipantStatus.Invited) return InvitationNotFound(bookingId, origin);
        if (!result.IsOpen) return await ClosedPage(bookingId, origin);
        Response.StatusCode = StatusCodes.Status409Conflict;
        return View("ActivityPreview", InvitationPage(result.Preview, origin) with
        {
            Banner = new BannerModel(BannerType.Error, "You have another joined booking at this time, so you can’t accept this invitation.")
        });
    }

    /* The expired invitation (Figma Join a room / invite-expired): the activity with a warning that names the start
       time and the organiser, and only the back button (409). The service has removed the invitation, so a Private
       booking is hidden from the preview now; the card is built here from the booking and its current seats. */
    private async Task<IActionResult> ExpiredPage(int bookingId, PageOrigin origin)
    {
        var booking = await _bookings.FindBookingWithOrganiser(bookingId);
        if (booking == null) return InvitationNotFound(bookingId, origin);
        var nowUtc = DateTime.UtcNow;
        var seats = (await _participants.GetParticipantsForBooking(bookingId)).Count(p => ParticipationRules.HoldsSeat(p, booking, nowUtc));
        var preview = new ActivityPreview(booking.BookingId, booking.Title, booking.Room.Name, booking.Room.Campus, booking.Room.Building,
            booking.Room.Floor, booking.StartUtc, booking.EndUtc, booking.ActivityProgramme, booking.CourseCode, seats, booking.Room.Capacity);
        var startText = CampusTimeConversion.TryToConvertToCampusTime(booking.StartUtc).ToString("HH:mm", System.Globalization.CultureInfo.InvariantCulture);
        var organiser = booking.OrganiserStudent?.Name ?? "the organiser";

        Response.StatusCode = StatusCodes.Status409Conflict;
        return View("ActivityPreview", new ActivityPreviewPageModel("Invitation preview", origin.Back, ActivitySearchBuilder.PreviewRows(preview))
        {
            Banner = new BannerModel(BannerType.Warning, $"This invitation expired when the activity started at {startText}. Ask {organiser} if you still want to join."),
            ShowNote = false,
            BackButtonLabel = origin.ButtonLabel,
            BackButtonHref = origin.ListHref
        });
    }

    // Ended or released (Figma Join a room / ended and released), with the back button for where the preview was opened.
    private async Task<IActionResult> ClosedPage(int bookingId, PageOrigin origin)
    {
        var booking = await _bookings.FindBookingById(bookingId);
        if (booking == null) return InvitationNotFound(bookingId, origin);
        return View("ActivityStatus", ActivityPages.Closed(booking, origin.Back, origin.ButtonLabel, origin.ListHref));
    }

    // Page not found (404). Once an invitation is gone it is reported as unavailable, whatever happened to it.
    private ViewResult InvitationNotFound(int bookingId, PageOrigin origin)
    {
        _logger.LogWarning("[InvitationsController] Invitation not found for the BookingId {BookingId}", bookingId);
        Response.StatusCode = StatusCodes.Status404NotFound;
        var lead = origin.From == "activities" ? ActivityPages.NotFoundLead : "This page is unavailable.";
        return View("ActivityStatus", ActivityPages.NotFound(origin.Back, lead, origin.ButtonLabel, origin.ListHref));
    }

    private string PreviewHref(int bookingId, PageOrigin origin) => Url.Action(nameof(Preview), new { bookingId, from = origin.From })!;

    private string DeclinePostHref(int bookingId, PageOrigin origin) => Url.Action(nameof(Decline), new { bookingId, from = origin.From })!;

    // The booking page, with the back link for where the preview was opened (My bookings is its default).
    private string DetailsHref(int bookingId, PageOrigin origin) =>
        Url.Action("Details", "Bookings", new { id = bookingId, from = origin.From is "dashboard" or "activities" ? origin.From : null })!;

    // Same handling as the booking pages: the profile went missing during the request.
    private async Task<IActionResult> MissingStudent()
    {
        _logger.LogError("[InvitationsController] Account {UserId} has no Student profile. The request was signed out.",
            User.FindFirstValue(ClaimTypes.NameIdentifier));
        await _accounts.SignOut(User);
        return RedirectToAction("Unavailable", "Account");
    }
}
