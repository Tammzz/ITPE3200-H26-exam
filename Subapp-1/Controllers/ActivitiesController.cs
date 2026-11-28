using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RoomBooking.DAL;
using RoomBooking.Helpers;
using RoomBooking.Models;
using RoomBooking.Service;
using RoomBooking.ViewModels;

namespace RoomBooking.Controllers;

/* Join a room: the activity search, the Filter activities page, the activity preview and Join activity.
   Signed-in students only. A guest gets the "Sign in to join a room" page, whose Sign in comes back to the same address.
   The discovery service decides what a student may see and the participation service checks every join again, so
   the controller only turns their answers into pages. Campus times from the address are converted to UTC here. */
[ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
public class ActivitiesController : Controller
{
    // Set by Join activity and Accept invitation, read once by the booking page as its information banner.
    public const string NoticeKey = "Notice";

    private readonly IActivityDiscoveryService _discovery;
    private readonly IParticipationService _participation;
    private readonly ICurrentStudentService _currentStudent;
    private readonly IAccountService _accounts;
    private readonly IRoomRepository _rooms; // The campus, building and floor options.
    private readonly IBookingRepository _bookings; // The student's own bookings (View booking on a card) and the ending of a closed booking.
    private readonly ILogger<ActivitiesController> _logger; // Warning lines for refused requests: ids and result names only.

    public ActivitiesController(IActivityDiscoveryService discovery, IParticipationService participation,
        ICurrentStudentService currentStudent, IAccountService accounts, IRoomRepository rooms, IBookingRepository bookings,
        ILogger<ActivitiesController> logger)
    {
        _discovery = discovery;
        _participation = participation;
        _currentStudent = currentStudent;
        _accounts = accounts;
        _rooms = rooms;
        _bookings = bookings;
        _logger = logger;
    }

    /* Join a room (Figma Join a room / search, search-member, filtered, no-results, load-error). The search lives in
       the address. Mobile and tablet show Date, Start, End, Filters and Find activities above the cards; desktop has
       the calendar, Start, End and the filters in the sidebar. Activities that overlap the chosen window are listed,
       including one already running. A card for a booking the student is already in says View booking. */
    [HttpGet]
    public async Task<IActionResult> Index(ActivitySearchInput q)
    {
        if (!SignedIn) return SignInRequired();
        if (await _currentStudent.GetStudentId(User) is not int studentId) return await MissingStudent();

        // One clock reading for the defaults, the search and the seat counts.
        var nowUtc = DateTime.UtcNow;
        var campusNow = CampusTimeConversion.TryToConvertToCampusTime(nowUtc);
        var today = DateOnly.FromDateTime(campusNow);
        ActivitySearchBuilder.ApplyDefaults(q, campusNow);
        var (campuses, buildings, floors) = await RoomLocationFilters.Check(_rooms, q);
        var date = q.Date!.Value;
        var start = q.Start!.Value;
        var end = q.End!.Value;

        // The form helpers show what ModelState holds before they look at the model, so ModelState is reset to the
        // values the page uses (as on Book a room). The one check here: the end must be after the start.
        ModelState.Clear();
        ShowInForm("date", BookingTimeOptions.Value(date));
        ShowInForm("start", BookingTimeOptions.Value(start));
        ShowInForm("end", BookingTimeOptions.Value(end));
        var endError = BookingTimeValidator.EndAfterStartError(start, end);
        if (endError != null) ModelState.AddModelError("end", endError);

        var cards = new List<ActivityCardModel>();
        var loadFailed = false;
        if (endError == null && ActivitySearchBuilder.TryToSearch(q, out var search))
        {
            try
            {
                var previews = await _discovery.SearchActivities(search, nowUtc);
                // Upcoming holds every booking the student organises or is (or was) a member of, so these cards say View booking.
                var ownIds = previews.Count == 0 ? [] : (await _bookings.GetBookings(new BookingListQuery
                {
                    StudentId = studentId, Tab = BookingTab.Upcoming, NowUtc = nowUtc
                })).Select(b => b.BookingId).ToHashSet();
                cards = previews.Select(p => ActivitySearchBuilder.ToCard(p,
                    ownIds.Contains(p.BookingId) ? DetailsHref(p.BookingId) : PreviewHref(p.BookingId, q),
                    ownIds.Contains(p.BookingId))).ToList();
            }
            catch (Exception e)
            {
                /* Only the search is caught, because the page has a designed load error that keeps the filters.
                   The search only reads (the due-release check rolls back on its own), so nothing half-saved remains. */
                _logger.LogError(e, "[ActivitiesController] Activity search failed to load");
                loadFailed = true;
                Response.StatusCode = StatusCodes.Status500InternalServerError;
            }
        }

        // Another day keeps the times and filters and puts the calendar back on that day's month.
        string DayHref(DateOnly day) => SearchHref(q, s =>
        {
            s.Date = day;
            s.Month = null;
        });
        // Another month only turns the calendar.
        string MonthHref(DateOnly month) => SearchHref(q, s =>
            s.Month = RoomSearchBuilder.SameMonth(month, date) ? null : RoomSearchBuilder.MonthValue(month));

        var fields = ActivitySearchBuilder.Fields(q);
        var clearFiltersHref = IndexHref(RoomSearchBuilder.Without(fields, ActivitySearchBuilder.FilterNames));
        var filters = FiltersModel(q, campuses, buildings, floors, clearFiltersHref, IndexHref(fields));
        filters.ApplyLabel = "Find activities";
        filters.ApplyId = "activity-find";
        filters.ClearId = "activity-clear-filters";
        filters.ClearFirst = true;

        return View(new ActivitySearchViewModel
        {
            Input = q,
            DateOptions = RoomSearchBuilder.DateOptions(date, campusNow),
            StartOptions = RoomSearchBuilder.TimeOptions(BookingTimeOptions.StartTimes),
            EndOptions = RoomSearchBuilder.TimeOptions(BookingTimeOptions.EndTimes),
            Calendar = RoomSearchBuilder.ToCalendar(RoomSearchBuilder.ShownMonth(q.Month, date, today), date, today, DayHref, MonthHref),
            Filters = filters,
            HasValidTime = endError == null,
            Cards = cards,
            LoadFailed = loadFailed,
            CountText = cards.Count == 1 ? "1 activity" : $"{cards.Count} activities",
            ActiveFilterCount = ActivitySearchBuilder.ActiveFilterCount(q),
            ClearFiltersHref = clearFiltersHref,
            TryAgainHref = IndexHref(fields),
            CarriedFields = RoomSearchBuilder.Only(fields, "month")
        });
    }

    // Filter activities (Figma Join a room / filters and filters-selected, mobile and tablet). Apply filters goes back
    // to Join a room (GET /Activities) with the chosen filters and the date and times this page was opened with.
    [HttpGet]
    public async Task<IActionResult> Filters(ActivitySearchInput q)
    {
        if (!SignedIn) return SignInRequired();
        if (await _currentStudent.GetStudentId(User) is null) return await MissingStudent();

        ActivitySearchBuilder.ApplyDefaults(q, CampusTimeConversion.TryToConvertToCampusTime(DateTime.UtcNow));
        var (campuses, buildings, floors) = await RoomLocationFilters.Check(_rooms, q);
        ModelState.Clear();

        var fields = ActivitySearchBuilder.Fields(q);
        var withoutFilters = RoomSearchBuilder.Without(fields, ActivitySearchBuilder.FilterNames);
        return View(FiltersModel(q, campuses, buildings, floors, IndexHref(withoutFilters), IndexHref(fields), withoutFilters));
    }

    /* The activity preview (Figma Join a room / preview and nursing-preview): what the activity is, with no members,
       chat or description, and Join activity. A full activity shows a disabled "Activity full" instead.
       Students who already have a place go elsewhere: members, former members and the organiser to the booking page,
       a student with an invitation to the invitation preview. An ended or released booking shows its status page.
       The address keeps the search, so the back link returns to the same results. */
    [HttpGet("Activities/{id:int}")]
    public async Task<IActionResult> Preview(int id, ActivitySearchInput q)
    {
        if (!SignedIn) return SignInRequired();
        if (await _currentStudent.GetStudentId(User) is not int studentId) return await MissingStudent();

        var result = await _discovery.GetActivityPreview(id, studentId, DateTime.UtcNow);
        if (result == null) return ActivityNotFound(id);
        if (!result.IsOpen) return await ClosedPage(id);
        switch (result.StudentStatus)
        {
            case ParticipantStatus.Joined or ParticipantStatus.CheckedOut:
                return Redirect(DetailsHref(id));
            case ParticipantStatus.Invited:
                return Redirect(InvitationHref(id));
        }
        return View("ActivityPreview", PreviewPage(result.Preview, q));
    }

    /* Join activity. The service runs the due-release check, then the membership, conflict and seat checks in one
       transaction, so two students cannot both take the last seat. A join (or a rejoin by a former member) opens the
       booking page with "You joined …" (Post/Redirect/Get). A full or overlapping activity shows the preview again with
       a banner (409). A student with an invitation goes to the invitation preview to accept it instead. */
    [HttpPost("Activities/Join/{id:int}"), ValidateAntiForgeryToken, Authorize]
    public async Task<IActionResult> Join(int id, ActivitySearchInput q)
    {
        if (await _currentStudent.GetStudentId(User) is not int studentId) return await MissingStudent();

        var result = await _participation.TryJoinBooking(id, studentId, DateTime.UtcNow);
        const string refused = "[ActivitiesController] Join refused with the result {Result} for the BookingId {BookingId}";
        switch (result)
        {
            case ResultsFromParticipation.Joined:
            case ResultsFromParticipation.Rejoined:
            case ResultsFromParticipation.AlreadyMember:
                var title = (await _bookings.FindBookingById(id))?.Title ?? "";
                TempData[NoticeKey] = result switch
                {
                    ResultsFromParticipation.Joined => $"You joined {title}.",
                    ResultsFromParticipation.Rejoined => $"You rejoined {title}.",
                    _ => "You have already joined this activity."
                };
                return Redirect(DetailsHref(id));
            case ResultsFromParticipation.AlreadyInvited:
                return Redirect(InvitationHref(id));
            case ResultsFromParticipation.Full:
                _logger.LogWarning(refused, result, id);
                return await RefusedPreview(id, studentId, q, "This activity is full. The last available seat has been taken.");
            case ResultsFromParticipation.Conflict:
                _logger.LogWarning(refused, result, id);
                return await RefusedPreview(id, studentId, q, "You have another joined booking at this time. Choose a different activity.");
            case ResultsFromParticipation.BookingClosed:
                _logger.LogWarning(refused, result, id);
                Response.StatusCode = StatusCodes.Status409Conflict;
                return await ClosedPage(id);
            case ResultsFromParticipation.BookingNotFound:
                return ActivityNotFound(id);
            default:
                throw new InvalidOperationException("Unexpected join result.");
        }
    }

    // The preview again after a refused join, with the banner that says why (409). The preview is read anew, so the
    // seats show the current count: a full activity gets the disabled "Activity full".
    private async Task<IActionResult> RefusedPreview(int id, int studentId, ActivitySearchInput q, string message)
    {
        var result = await _discovery.GetActivityPreview(id, studentId, DateTime.UtcNow);
        if (result == null) return ActivityNotFound(id);
        if (!result.IsOpen) return await ClosedPage(id);
        Response.StatusCode = StatusCodes.Status409Conflict;
        return View("ActivityPreview", PreviewPage(result.Preview, q) with { Banner = new BannerModel(BannerType.Error, message) });
    }

    private ActivityPreviewPageModel PreviewPage(ActivityPreview preview, ActivitySearchInput q)
    {
        var searchHref = IndexHref(ActivitySearchBuilder.Fields(q));
        var full = ActivitySearchBuilder.IsFull(preview);
        return new ActivityPreviewPageModel("Activity preview", new BackLinkModel("Join a room", searchHref), ActivitySearchBuilder.PreviewRows(preview))
        {
            PostHref = full ? null : Url.Action(nameof(Join), new { id = preview.BookingId }) + QueryString.Create(ActivitySearchBuilder.Fields(q)),
            PostLabel = "Join activity",
            PendingLabel = "Joining…",
            DisabledLabel = full ? "Activity full" : null,
            BackButtonLabel = "Back to activities",
            BackButtonHref = searchHref
        };
    }

    // The filter controls, for the desktop sidebar and the Filter activities page, with Activity programme and Activity course.
    private static RoomFiltersModel FiltersModel(ActivitySearchInput q, List<string> campuses, List<string> buildings, List<int> floors,
        string clearFiltersHref, string resultsHref, IReadOnlyList<KeyValuePair<string, string?>>? carried = null)
    {
        var model = RoomSearchBuilder.ToFiltersModel(q, campuses, buildings, floors, clearFiltersHref, resultsHref, carried ?? []);
        model.Activity = q;
        model.ProgrammeOptions = ActivitySearchBuilder.ProgrammeOptions();
        model.CourseOptions = ActivitySearchBuilder.CourseOptions();
        return model;
    }

    // Ended or released (Figma Join a room / ended and released), with Back to activities.
    private async Task<IActionResult> ClosedPage(int id)
    {
        var booking = await _bookings.FindBookingById(id);
        if (booking == null) return ActivityNotFound(id);
        return View("ActivityStatus", ActivityPages.Closed(booking, JoinARoomBack, "Back to activities", Url.Action(nameof(Index))!));
    }

    // Page not found for Join a room (Figma Join a room / not-found): the back link and Back to activities (404).
    private ViewResult ActivityNotFound(int bookingId)
    {
        _logger.LogWarning("[ActivitiesController] Activity not found for the BookingId {BookingId}", bookingId);
        Response.StatusCode = StatusCodes.Status404NotFound;
        return View("ActivityStatus", ActivityPages.NotFound(JoinARoomBack, ActivityPages.NotFoundLead, "Back to activities", Url.Action(nameof(Index))!));
    }

    /* Figma Join a room / sign-in-required. Sign in returns to this address afterwards. Guests have no Dashboard,
       so the back link goes to Book a room, which is open to them. The guest header marks Join a room. */
    private ViewResult SignInRequired()
    {
        var here = Request.PathBase + Request.Path + Request.QueryString;
        ViewData["ActiveNav"] = "Activities";
        return View("ActivityStatus", ActivityPages.SignInRequired(new BackLinkModel("Book a room", Url.Action("Index", "Rooms")!),
            Url.Action("Login", "Account", new { returnUrl = here.ToString() })!));
    }

    private BackLinkModel JoinARoomBack => new("Join a room", Url.Action(nameof(Index))!);

    private bool SignedIn => User.Identity?.IsAuthenticated == true;

    private string IndexHref(IEnumerable<KeyValuePair<string, string?>> fields) => Url.Action(nameof(Index)) + QueryString.Create(fields);

    // Join a room with the current search and one change to it (another day or month).
    private string SearchHref(ActivitySearchInput q, Action<ActivitySearchInput> change)
    {
        var copy = q.Copy();
        change(copy);
        return IndexHref(ActivitySearchBuilder.Fields(copy));
    }

    private string PreviewHref(int id, ActivitySearchInput q) =>
        Url.Action(nameof(Preview), new { id }) + QueryString.Create(ActivitySearchBuilder.Fields(q));

    // The booking page opened from Join a room: its back link and last button return here.
    private string DetailsHref(int id) => Url.Action("Details", "Bookings", new { id, from = "activities" })!;

    private string InvitationHref(int id) => Url.Action("Preview", "Invitations", new { bookingId = id, from = "activities" })!;

    // Puts a value in ModelState as text, which is what the Field template's dropdown compares with its options.
    private void ShowInForm(string field, string value) => ModelState.SetModelValue(field, value, value);

    /* A signed-in account without a Student profile. The session check normally signs these out before a page
       runs, so reaching this means the profile went missing during the request. Same handling as the booking pages. */
    private async Task<IActionResult> MissingStudent()
    {
        _logger.LogError("[ActivitiesController] Account {UserId} has no Student profile. The request was signed out.",
            User.FindFirstValue(ClaimTypes.NameIdentifier));
        await _accounts.SignOut(User);
        return RedirectToAction("Unavailable", "Account");
    }
}
