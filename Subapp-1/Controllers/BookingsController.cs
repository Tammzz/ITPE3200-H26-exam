using System.Globalization;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using RoomBooking.DAL;
using RoomBooking.Helpers;
using RoomBooking.Models;
using RoomBooking.Service;
using RoomBooking.ViewModels;

namespace RoomBooking.Controllers;

/* My bookings, the create journey and Booking details. The controller owns address clean-up, input validation,
   mapping and the access check for the signed-in student; services own existence and overlap checks.
   Every page needs sign-in, so a guest is sent to Sign in and comes back to the same address afterwards. */
[Authorize]
[ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
public class BookingsController : Controller
{
    private readonly IRoomRepository _rooms;
    private readonly IBookingRepository _bookings;
    private readonly IBookingService _bookingService;
    private readonly ICurrentStudentService _currentStudent;
    private readonly IBookingAccessService _access;
    private readonly IAccountService _accounts;
    private readonly IAttendanceService _attendance;
    private readonly BookingDraftProtection _drafts;
    private readonly ILogger<BookingsController> _logger; // Warning lines for refused requests: ids, result names and counts only.

    public BookingsController(IRoomRepository rooms, IBookingRepository bookings,
        BookingDraftProtection drafts, ILogger<BookingsController> logger, IBookingService bookingService,
        ICurrentStudentService currentStudent, IBookingAccessService access, IAccountService accounts,
        IAttendanceService attendance)
    {
        _rooms = rooms;
        _bookings = bookings;
        _bookingService = bookingService;
        _currentStudent = currentStudent;
        _access = access;
        _accounts = accounts;
        _attendance = attendance;
        _drafts = drafts;
        _logger = logger;
    }

    // My bookings (screens 05 to 05g, 09, 10 and 12). The whole list state lives in the address:
    // tab, search, range (always the applied range) and filters=open for the panel.
    [HttpGet]
    public async Task<IActionResult> Index(string? tab, string? search, string? range, string? filters)
    {
        var state = BookingListBuilder.Read(tab, search, range, filters);

        // One clock reading splits Upcoming from Past and picks the week.
        var nowUtc = DateTime.UtcNow;
        await _attendance.ProcessDueRelease(nowUtc);
        var today = DateOnly.FromDateTime(CampusTimeConversion.TryToConvertToCampusTime(nowUtc));
        var week = state.ThisWeek ? BookingListBuilder.Week(today) : null;

        // The repository ignores a range unless both bounds are set, so they are sent together or not at all.
        if (await _currentStudent.GetStudentId(User) is not int studentId) return await MissingStudent();
        var bookings = (await _bookings.GetBookings(new BookingListQuery
        {
            StudentId = studentId,
            Tab = state.Tab,
            Search = state.Search,
            FromUtc = week?.FromUtc,
            ToUtc = week?.ToUtc,
            NowUtc = nowUtc
        })).ToList();

        // Every link closes the panel except the filter button, which toggles it.
        var closed = state with { FiltersOpen = false };
        var clearSearchHref = ListHref(closed with { Search = null });
        var clearFiltersHref = ListHref(closed with { ThisWeek = false });

        // The dropdown reads ModelState before the model, so an unknown range in the address would leave it unselected.
        ModelState.Clear();
        return View(new BookingListViewModel
        {
            Tab = state.Tab,
            Search = state.Search,
            Range = state.Range,
            FiltersOpen = state.FiltersOpen,
            Items = bookings.Select(b => BookingDisplay.ToCard(b, Url.Action(nameof(Details), new { id = b.BookingId })!)).ToList(),
            CountText = BookingListBuilder.CountText(bookings.Count, state.Search, week),
            Tabs = new BookingTabsModel(state.Tab,
                ListHref(closed with { Tab = BookingTab.Upcoming }),
                ListHref(closed with { Tab = BookingTab.Past })),
            RangeOptions =
            [
                new SelectListItem("Any time", BookingListBuilder.AnyRange, !state.ThisWeek),
                new SelectListItem("This week", BookingListBuilder.WeekRange, state.ThisWeek)
            ],
            FiltersHref = ListHref(state with { FiltersOpen = !state.FiltersOpen }),
            ClearSearchHref = clearSearchHref,
            ClearFiltersHref = clearFiltersHref,
            Empty = bookings.Count > 0 ? null
                : BookingListBuilder.EmptyPanel(state, Url.Action("Index", "Rooms")!, clearSearchHref, clearFiltersHref)
        });
    }

    // Initial selection, unchanged draft return, or an explicit selection accepted from the room journey.
    [HttpGet]
    public async Task<IActionResult> Create(int roomId, DateOnly? date, TimeOnly? start, TimeOnly? end,
        string? draft, string? draftReturn)
    {
        var input = new BookingFormInput { RoomId = roomId, Date = date, Start = start, End = end };
        ModelState.Clear();
        if (draft != null || draftReturn != null)
        {
            var snapshot = _drafts.Read(draft);
            // A draft taken on Edit booking belongs to that booking; it never opens as a new booking.
            if (snapshot == null || !snapshot.IsFor(null) || draftReturn is not ("restore" or "selection")) return DraftUnavailable();
            input = snapshot.ToInput();
            if (draftReturn == "selection")
            {
                if (snapshot.Purpose == "return") return DraftUnavailable();
                if (snapshot.Purpose == "change-room") input.RoomId = roomId;
                input.Date = date;
                input.Start = start;
                input.End = end;
            }
            // Text remains exact on return, including whitespace which MVC normally turns into null.
            ShowValue("Title", snapshot.Title);
            ShowValue("Description", snapshot.Description);
        }
        var room = await _rooms.GetById(input.RoomId);
        return room == null ? RoomNotFound(input.RoomId) : Form(input, room);
    }

    // Navigation posts current controls even without JavaScript. It neither validates a booking nor saves one.
    // From Edit booking it is Change room: the booking id goes into the draft and into the address, so Book a
    // room and the room page leave that booking out of their checks and return to its edit form.
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Navigate(BookingNavigationInput navigation)
    {
        // The posted command is free text, so the log says "unknown" instead of repeating it.
        if (navigation.Command is not ("change-room" or "edit-time"))
        {
            _logger.LogWarning("[BookingsController] Navigation refused for the command {Command}", "unknown");
            return BadRequest();
        }
        // The edit form has its date and time fields at every width, so it only ever changes the room.
        // The command has passed the check above, so here it is a known value and safe to log.
        if (navigation.BookingId != null && navigation.Command != "change-room")
        {
            _logger.LogWarning("[BookingsController] Navigation refused for the command {Command} on the BookingId {BookingId}",
                navigation.Command, navigation.BookingId);
            return BadRequest();
        }
        if (navigation.BookingId is int editedId)
        {
            if (await _currentStudent.GetStudentId(User) is not int studentId) return await MissingStudent();
            var (_, refusal) = await FindOrganisedBooking(editedId, studentId);
            if (refusal != null) return refusal;
        }
        var room = await _rooms.GetById(navigation.Input.RoomId);
        if (room == null) return RoomNotFound(navigation.Input.RoomId);
        var payload = _drafts.Protect(Capture(navigation.Input, navigation.Command, navigation.BookingId));
        var values = new { id = room.RoomId, date = Attempted("Date"), start = Attempted("Start"),
            end = Attempted("End"), draft = payload, draftReturn = "selection" };
        return navigation.Command == "edit-time"
            ? RedirectToAction("Details", "Rooms", values)
            : RedirectToAction("Index", "Rooms", new { values.date, values.start, values.end, bookingId = navigation.BookingId, values.draft, values.draftReturn });
    }

    // Review deliberately does not call Create or reserve availability. It renders directly after validation.
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Review([Bind(Prefix = "Input")] BookingFormInput input)
    {
        var room = await _rooms.GetById(input.RoomId);
        if (room == null) return RoomNotFound(input.RoomId);
        var banner = Validate(input, out _, out _);
        if (!ModelState.IsValid)
        {
            // The count only: the messages and the typed values stay out of the log.
            _logger.LogWarning("[BookingsController] Booking review failed validation with {ErrorCount} errors for the RoomId {RoomId}",
                ModelState.ErrorCount, input.RoomId);
            return Form(input, room, banner);
        }
        // "Booked by" on the receipt is the signed-in student, who becomes the organiser on Confirm booking.
        if (await _currentStudent.GetStudent(User) is not Student student) return await MissingStudent();
        var payload = _drafts.Protect(Capture(input, "return"));
        var back = Url.Action(nameof(Create), new { draft = payload, draftReturn = "restore" })!;
        ViewData["ActiveNav"] = "Rooms";
        return View(new BookingReviewViewModel(input, Receipt(input, room, student.Name), back));
    }

    // Hidden fields are untrusted input. A fresh clock reading rejects a start that passed during Review.
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind(Prefix = "Input")] BookingFormInput input)
    {
        var room = await _rooms.GetById(input.RoomId);
        if (room == null) return RoomNotFound(input.RoomId);
        var banner = Validate(input, out var startUtc, out var endUtc);
        if (!ModelState.IsValid)
        {
            _logger.LogWarning("[BookingsController] Booking creation failed validation with {ErrorCount} errors for the RoomId {RoomId}",
                ModelState.ErrorCount, input.RoomId);
            return Form(input, room, banner);
        }

        if (await _currentStudent.GetStudentId(User) is not int studentId) return await MissingStudent();
        /* Name stays empty: "Booked by" comes from the organiser's profile, so a deleted account leaves no old name behind.
           The title is saved without spaces around it; the Required rule has already rejected an empty one. */
        var booking = new Booking
        {
            RoomId = input.RoomId, Title = input.Title.Trim(), Description = input.Description,
            StartUtc = startUtc, EndUtc = endUtc, Type = BookingType.StudentBooking,
            OrganiserStudentId = studentId //From the current student, never the form. TryCreateBooking also saves their Joined row.
        };
        var result = await _bookingService.TryCreateBooking(booking, DateTime.UtcNow);
        // A refused save writes one line with the result's name; a saved booking writes nothing.
        const string refused = "[BookingsController] Booking creation failed with the result {Result} for the RoomId {RoomId}";
        switch (result)
        {
            case ResultsFromBooking.Success:
                return RedirectToAction(nameof(Confirmation), new { id = booking.BookingId });
            case ResultsFromBooking.Clash:
                _logger.LogWarning(refused, result, input.RoomId);
                return Form(input, room, BookingTimeValidator.RoomUnavailable, clash: true);
            case ResultsFromBooking.NotFoundRoom:
                _logger.LogWarning(refused, result, input.RoomId);
                return NotFound();
            case ResultsFromBooking.InvalidTimeRange:
                // The form rules should stop this first, so a line here points to a gap between them and the repository.
                _logger.LogWarning(refused, result, input.RoomId);
                ModelState.AddModelError("Input.End", $"Choose an end time after {BookingTimeOptions.Value(input.Start!.Value)}.");
                return Form(input, room, "The end time must be later than the start time.");
            default:
                throw new InvalidOperationException("Unexpected booking creation result.");
        }
    }

    // Confirmation reads the persisted record; it never fabricates a successful booking from posted values.
    // It is the organiser's receipt, so other students get the same answers as on Edit booking.
    [HttpGet]
    public async Task<IActionResult> Confirmation(int id)
    {
        if (await _currentStudent.GetStudentId(User) is not int studentId) return await MissingStudent();
        var (booking, refusal) = await FindOrganisedBooking(id, studentId);
        if (refusal != null) return refusal;
        ViewData["ActiveNav"] = "Rooms";
        return View(Receipt(ToInput(booking!), booking!.Room, BookingDisplay.OrganiserName(booking)) with { BookingId = booking.BookingId });
    }

    /* Booking details (screens 04 and 07): the booking with its directions. The organiser also gets Edit booking
       and Delete booking. Joined and checked-out members read the same page without them.
       The view shows the "Changes saved" toast when TempData holds one. */
    [HttpGet]
    public async Task<IActionResult> Details(int id)
    {
        if (await _currentStudent.GetStudentId(User) is not int studentId) return await MissingStudent();
        var result = await _access.GetAccess(id, studentId, DateTime.UtcNow);
        return result.Access switch
        {
            BookingAccess.Organiser => DetailsPage(result.Booking!, canManage: true, deleteDialog: false),
            BookingAccess.Member => DetailsPage(result.Booking!, canManage: false, deleteDialog: false),
            BookingAccess.Denied => BookingDenied(id, result.Access),
            _ => BookingNotFound(id)
        };
    }

    // Delete confirmation (screen 08): Booking details with the "Delete booking?" dialog over it.
    // It has its own address, so it works without JavaScript and the browser's Back closes it. Nothing is deleted here.
    [HttpGet]
    public async Task<IActionResult> Delete(int id)
    {
        if (await _currentStudent.GetStudentId(User) is not int studentId) return await MissingStudent();
        var (booking, refusal) = await FindOrganisedBooking(id, studentId);
        return refusal ?? DetailsPage(booking!, canManage: true, deleteDialog: true);
    }

    // Delete booking in the dialog (screens 09 and 12). The booking must still be the student's own;
    // a second press, or a booking that is already gone, answers 404. A delete redirects to My bookings,
    // which reads the toast once (Post/Redirect/Get), on the tab the booking was listed on.
    [HttpPost, ActionName(nameof(Delete)), ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        if (await _currentStudent.GetStudentId(User) is not int studentId) return await MissingStudent();
        var (booking, refusal) = await FindOrganisedBooking(id, studentId);
        if (refusal != null) return refusal;
        var listHref = ListHrefFor(booking!);

        /* The service checks the organiser and the start again inside its transaction, so a booking that started
           or changed organiser after this page loaded is refused. Refusals show the Something went wrong page
           with its general message. */
        //TODO: S04T07 replaces the 403 and 409 with the cancel page's own messages.
        var result = await _bookingService.TryCancelBooking(id, studentId, DateTime.UtcNow);
        const string refused = "[BookingsController] Booking cancellation failed with the result {Result} for the BookingId {BookingId}";
        switch (result)
        {
            case ResultsFromCancellation.Cancelled:
                TempData["Toast"] = "Booking deleted";
                return LocalRedirect(listHref);
            case ResultsFromCancellation.BookingNotFound:
                // The booking was found a moment ago, so it went in between, for example after a second press.
                _logger.LogWarning(refused, result, id);
                return NotFound();
            case ResultsFromCancellation.AccessDenied:
                _logger.LogWarning(refused, result, id);
                return StatusCode(StatusCodes.Status403Forbidden);
            case ResultsFromCancellation.AlreadyStarted:
                _logger.LogWarning(refused, result, id);
                return StatusCode(StatusCodes.Status409Conflict);
            default:
                throw new InvalidOperationException("Unexpected booking cancellation result.");
        }
    }

    // The page behind Details and Delete: the same booking and content, with or without the dialog.
    // canManage is true for the organiser only, and adds the Edit and Delete links.
    private ViewResult DetailsPage(Booking booking, bool canManage, bool deleteDialog)
    {
        // Stored times are UTC; every text on the page is campus time.
        var start = CampusTimeConversion.TryToConvertToCampusTime(booking.StartUtc);
        var end = CampusTimeConversion.TryToConvertToCampusTime(booking.EndUtc);
        var room = booking.Room;
        var location = $"{room.Campus} · {room.Building} · Floor {room.Floor}";

        // The rows in the frame's order. A booking without a description has no description row;
        // a description keeps its line breaks, as on Check your booking.
        var rows = new List<InfoRowModel>
        {
            new("student", $"Booked by {BookingDisplay.OrganiserName(booking)}"),
            new("room", $"Room {room.Name}"),
            new("campus-and-area", location),
            new("date-and-time", $"{BookingDisplay.DateText(start)} · {BookingDisplay.TimeRangeText(start, end)}")
        };
        if (!string.IsNullOrWhiteSpace(booking.Description))
        {
            rows.Add(new("description", booking.Description) { KeepLineBreaks = true });
        }

        // The dialog (Figma Panel / Message, Type=Dialog): the booking in two lines, what deleting does, then
        // Delete booking as a POST form with the antiforgery token and Keep booking as a link back.
        // Keep booking opens Booking details at the Delete booking button, where the student was.
        var keepHref = Url.Action(nameof(Details), new { id = booking.BookingId }) + "#delete-booking";
        var dialog = !deleteDialog ? null
            : new MessagePanelModel(MessagePanelType.Dialog, "Delete booking?", "This deletes the booking and releases the room.")
            {
                TitleId = "delete-dialog-title",
                FocusTitle = true,
                Details = [$"{booking.Title} · {room.Name}", $"{BookingDisplay.DateText(start)} · {BookingDisplay.TimeRangeText(start, end)}"],
                PrimaryAction = new MessageActionModel("Delete booking", Url.Action(nameof(Delete), new { id = booking.BookingId })!, IsPost: true),
                SecondaryAction = new MessageActionModel("Keep booking", keepHref)
            };

        return View("Details", new BookingDetailsModel(
            booking.BookingId,
            new BackLinkModel("My bookings", ListHrefFor(booking)),
            new InfoListModel(rows) { Title = booking.Title },
            new FloorPlanModel(room.Name, location, FloorPlans.For(room)),
            EditHref: canManage ? Url.Action(nameof(Edit), new { id = booking.BookingId }) : null,
            DeleteHref: canManage ? Url.Action(nameof(Delete), new { id = booking.BookingId }) : null)
        {
            DeleteDialog = dialog,
            KeepHref = dialog == null ? null : keepHref
        });
    }

    // Edit booking (screen 06): the form filled in with the saved booking. Nothing changes until Save changes.
    // The other values belong to Change room, which leaves through Navigate and comes back here:
    // - draft: what was typed on the form before leaving. draftReturn=restore is Cancel (the form as it was);
    //   draftReturn=selection is Continue to booking, which also brings the values below.
    // - roomId, date, start and end: the room and time chosen on Book a room or the room page. They only fill
    //   in the form. A value that is not in the address comes from the draft, or else from the saved booking.
    //   A date or time that is in the address but unusable is not replaced: it shows its message on the form.
    [HttpGet]
    public async Task<IActionResult> Edit(int id, int? roomId, DateOnly? date, TimeOnly? start, TimeOnly? end,
        string? draft, string? draftReturn)
    {
        if (await _currentStudent.GetStudentId(User) is not int studentId) return await MissingStudent();
        var (found, refusal) = await FindOrganisedBooking(id, studentId);
        if (refusal != null) return refusal;
        var booking = found!;

        // The draft must have been taken on this booking's edit form.
        var input = ToInput(booking);
        BookingDraft? snapshot = null;
        if (draft != null || draftReturn != null)
        {
            snapshot = _drafts.Read(draft);
            if (snapshot == null || !snapshot.IsFor(id) || snapshot.Purpose != "change-room"
                || draftReturn is not ("restore" or "selection")) return DraftUnavailable(id);
            input = snapshot.ToInput();
        }

        // Cancel brings the form back unchanged, so nothing else in the address applies to it.
        // Otherwise a value counts as sent when its name is in the address, also when it is empty or unreadable.
        bool Sent(string name) => draftReturn != "restore" && Request.Query.ContainsKey(name);
        if (Sent("roomId")) input.RoomId = roomId ?? 0;
        if (Sent("date")) input.Date = date;
        if (Sent("start")) input.Start = start;
        if (Sent("end")) input.End = end;
        var timeSent = Sent("date") || Sent("start") || Sent("end");

        // An unknown room (also an unreadable id, which is 0 here) is a 404, as on Add booking details.
        var room = input.RoomId == booking.RoomId ? booking.Room : await _rooms.GetById(input.RoomId);
        if (room == null) return RoomNotFound(input.RoomId);

        // The form helpers read ModelState before the model, so it starts empty: the binder's own messages for
        // the address values go, and Form() fills in the date and times.
        ModelState.Clear();

        // A date or time from the address is checked like a submitted one, with the edit rules, and its
        // messages show straight away. A plain visit and Cancel check nothing.
        string? banner = null;
        if (timeSent)
        {
            input.Date = BookingTimeOptions.Readable(input.Date);
            var errors = BookingTimeValidator.ValidateEdit(input.Date, input.Start, input.End,
                CampusTimeConversion.TryToConvertToCampusTime(DateTime.UtcNow),
                CampusTimeConversion.TryToConvertToCampusTime(booking.StartUtc));
            foreach (var error in errors) ModelState.AddModelError("Input." + error.Field, error.Message);
            banner = BookingTimeValidator.Banner(errors);
        }

        // Text remains exact on return, including whitespace which MVC normally turns into null.
        if (snapshot != null)
        {
            ShowValue("Title", snapshot.Title);
            ShowValue("Description", snapshot.Description);
        }
        return Form(input, room, banner, editing: booking);
    }

    // Save changes (the edit recovery states and screen 07). There is no review step: the values are checked,
    // then saved once through the repository, which makes the real overlap check and leaves this booking itself
    // out of it. Problems show on the form with the submitted values; a save redirects to Booking details.
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind(Prefix = "Input")] BookingFormInput input)
    {
        if (await _currentStudent.GetStudentId(User) is not int studentId) return await MissingStudent();
        var (found, refusal) = await FindOrganisedBooking(id, studentId);
        if (refusal != null) return refusal;
        var existing = found!;
        var room = await _rooms.GetById(input.RoomId);
        if (room == null) return RoomNotFound(input.RoomId);

        var banner = Validate(input, out var startUtc, out var endUtc, editing: existing);
        if (!ModelState.IsValid)
        {
            _logger.LogWarning("[BookingsController] Booking update failed validation with {ErrorCount} errors for the BookingId {BookingId} and RoomId {RoomId}",
                ModelState.ErrorCount, id, input.RoomId);
            return Form(input, room, banner, editing: existing);
        }

        // Only what the form edits is sent. The repository keeps the organiser and the booking type.
        // The form has no visibility or activity fields yet (S04T07), so the stored values are sent back unchanged.
        var result = await _bookingService.TryUpdateBooking(new Booking
        {
            BookingId = id, RoomId = input.RoomId, Title = input.Title.Trim(), Description = input.Description,
            StartUtc = startUtc, EndUtc = endUtc,
            Visibility = existing.Visibility, ActivityProgramme = existing.ActivityProgramme, CourseCode = existing.CourseCode
        }, DateTime.UtcNow);
        // A refused save writes one line with the result's name; a saved booking writes nothing.
        const string refused = "[BookingsController] Booking update failed with the result {Result} for the BookingId {BookingId} and RoomId {RoomId}";
        switch (result)
        {
            case ResultsFromBooking.Success:
                // Post/Redirect/Get: Booking details reads the toast once, so a refresh neither saves again nor repeats it.
                TempData["Toast"] = "Changes saved";
                return RedirectToAction(nameof(Details), new { id });
            case ResultsFromBooking.Clash:
                _logger.LogWarning(refused, result, id, input.RoomId);
                return Form(input, room, BookingTimeValidator.EditConflict, editing: existing);
            case ResultsFromBooking.BookingNotFound:
            case ResultsFromBooking.NotFoundRoom:
                _logger.LogWarning(refused, result, id, input.RoomId);
                return NotFound();
            case ResultsFromBooking.InvalidTimeRange:
                // As on Create: the form rules should stop this first.
                _logger.LogWarning(refused, result, id, input.RoomId);
                ModelState.AddModelError("Input.End", $"Choose an end time after {BookingTimeOptions.Value(input.Start!.Value)}.");
                return Form(input, room, "The end time must be later than the start time.", editing: existing);
            default:
                throw new InvalidOperationException("Unexpected booking update result.");
        }
    }

    // A missing/expired/altered draft is visible, rather than silently dropping an unfinished booking.
    // With bookingId the lost draft belonged to an edit: the page then leads back to that booking, whose saved
    // values are untouched, instead of to Book a room.
    // A status page, so guests reach it too: RoomsController sends any visitor here when a draft is lost.
    [HttpGet, AllowAnonymous]
    public IActionResult DraftUnavailable(int? bookingId = null)
    {
        // Every lost-draft path ends here, also the redirects from RoomsController, so this is the one place it is logged.
        if (bookingId is int editedId)
        {
            _logger.LogWarning("[BookingsController] Booking draft unavailable for the BookingId {BookingId}", editedId);
        }
        else
        {
            _logger.LogWarning("[BookingsController] Booking draft unavailable for a new booking");
            ViewData["ActiveNav"] = "Rooms";
        }
        return View("DraftUnavailable", bookingId);
    }

    // Log, then answer, as the course's ItemController does. NotFound() has no text, because a text would
    // show in place of the Page not found view.
    private NotFoundResult BookingNotFound(int bookingId)
    {
        _logger.LogWarning("[BookingsController] Booking not found for the BookingId {BookingId}", bookingId);
        return NotFound();
    }

    private NotFoundResult RoomNotFound(int roomId)
    {
        _logger.LogWarning("[BookingsController] Room not found for the RoomId {RoomId}", roomId);
        return NotFound();
    }

    /* The booking for the organiser-only pages (Edit, Delete, Confirmation and Change room), or the answer for
       everyone else: 404 when the booking is hidden from this student, 403 when they can see it but do not
       organise it. A campus block or an unknown id is hidden. */
    private async Task<(Booking? Booking, IActionResult? Refusal)> FindOrganisedBooking(int id, int studentId)
    {
        var result = await _access.GetAccess(id, studentId, DateTime.UtcNow);
        return result.Access switch
        {
            BookingAccess.Organiser => (result.Booking, null),
            BookingAccess.Hidden => (null, BookingNotFound(id)),
            _ => (null, BookingDenied(id, result.Access))
        };
    }

    // 403 shows the Access denied page through the status pages. The log names the access level, not the student.
    private StatusCodeResult BookingDenied(int bookingId, BookingAccess access)
    {
        _logger.LogWarning("[BookingsController] Access denied as {Access} for the BookingId {BookingId}", access, bookingId);
        return StatusCode(StatusCodes.Status403Forbidden);
    }

    /* A signed-in account without a Student profile. The session check normally signs these out before a page
       runs, so reaching this means the profile went missing during the request. Same handling as the Dashboard. */
    private async Task<IActionResult> MissingStudent()
    {
        _logger.LogError("[BookingsController] Account {UserId} has no Student profile. The request was signed out.",
            User.FindFirstValue(ClaimTypes.NameIdentifier));
        await _accounts.SignOut(User);
        return RedirectToAction("Unavailable", "Account");
    }

    // A saved booking as form input, with its UTC times as a campus date, start and end.
    private static BookingFormInput ToInput(Booking booking)
    {
        var start = CampusTimeConversion.TryToConvertToCampusTime(booking.StartUtc);
        var end = CampusTimeConversion.TryToConvertToCampusTime(booking.EndUtc);
        return new BookingFormInput
        {
            RoomId = booking.RoomId, Title = booking.Title, Description = booking.Description,
            Date = DateOnly.FromDateTime(start), Start = TimeOnly.FromDateTime(start), End = TimeOnly.FromDateTime(end)
        };
    }

    // Annotations retain title/description errors; only time binder errors are replaced with approved copy.
    // editing is the saved booking on Edit booking: its unchanged date and start are left out of the rules
    // about the past (BookingTimeValidator.ValidateEdit), and the form has one banner of its own.
    private string? Validate(BookingFormInput input, out DateTime startUtc, out DateTime endUtc, Booking? editing = null)
    {
        startUtc = endUtc = default;
        var now = CampusTimeConversion.TryToConvertToCampusTime(DateTime.UtcNow);
        input.Date = BookingTimeOptions.Readable(input.Date);
        foreach (var field in new[] { "Date", "Start", "End" }) ModelState.Remove("Input." + field);
        var errors = editing == null
            ? BookingTimeValidator.Validate(input.Date, input.Start, input.End, now)
            : BookingTimeValidator.ValidateEdit(input.Date, input.Start, input.End, now,
                CampusTimeConversion.TryToConvertToCampusTime(editing.StartUtc));
        foreach (var error in errors) ModelState.AddModelError("Input." + error.Field, error.Message);

        // Campus-local Date + Time has no machine-local offset. Oslo supplies both summer and winter offsets.
        if (errors.Count == 0)
        {
            if (!CampusTimeConversion.TryConvertToUtc(input.Date!.Value.ToDateTime(input.Start!.Value), out startUtc))
                ModelState.AddModelError("Input.Start", "This time doesn't exist on that date. Choose another time.");
            if (!CampusTimeConversion.TryConvertToUtc(input.Date!.Value.ToDateTime(input.End!.Value), out endUtc))
                ModelState.AddModelError("Input.End", "This time doesn't exist on that date. Choose another time.");
        }
        var missingTitle = string.IsNullOrWhiteSpace(input.Title);
        var textErrors = new[] { "Input.Title", "Input.Description" }.Any(key => ModelState[key]?.Errors.Count > 0);
        if (missingTitle && errors.Count == 0 && ModelState["Input.Description"]?.Errors.Count is not > 0)
            return "Enter a booking title.";
        if (missingTitle && errors.Count > 0 && errors.All(e => e.Rule == BookingTimeRule.Missing)
            && ModelState["Input.Description"]?.Errors.Count is not > 0)
            return "Enter a title and select a date, start time and end time.";
        // Edit booking only (spec 03, Copy and validation): a missing title together with an end that is not after the start.
        if (editing != null && missingTitle && errors.Count > 0 && errors.All(e => e.Rule == BookingTimeRule.EndNotAfterStart)
            && ModelState["Input.Description"]?.Errors.Count is not > 0)
            return "Enter a booking title and choose an end time after the start time.";
        if (textErrors) return "Check the highlighted fields.";
        return BookingTimeValidator.Banner(errors) ?? (ModelState.IsValid ? null : "Check the highlighted fields.");
    }

    // Reuse the existing dropdown helpers. Invalid selections never get silently replaced by a bookable default.
    // Add booking details and Edit booking are built here from the same model; editing is the saved booking
    // on Edit, which picks the Edit view and keeps My bookings as the active nav item.
    private ViewResult Form(BookingFormInput input, Room room, string? banner = null, bool clash = false, Booking? editing = null)
    {
        input.Date = BookingTimeOptions.Readable(input.Date);
        var now = CampusTimeConversion.TryToConvertToCampusTime(DateTime.UtcNow);
        var validStart = input.Start is TimeOnly s && BookingTimeOptions.StartTimes.Contains(s);
        var validEnd = input.End is TimeOnly e && BookingTimeOptions.EndTimes.Contains(e);
        ShowValue("Date", input.Date is DateOnly day ? BookingTimeOptions.Value(day) : "");
        ShowValue("Start", input.Start is TimeOnly start && (validStart || !BookingTimeOptions.IsInsideHours(start)) ? BookingTimeOptions.Value(start) : "");
        ShowValue("End", input.End is TimeOnly end && (validEnd || !BookingTimeOptions.IsInsideHours(end)) ? BookingTimeOptions.Value(end) : "");
        if (editing == null) ViewData["ActiveNav"] = "Rooms";
        return View(editing == null ? "Create" : "Edit", new BookingFormViewModel
        {
            Input = input,
            IsEdit = editing != null,
            BookingId = editing?.BookingId,
            Room = new RoomSummaryModel(room.Name, room.Capacity, EquipmentOptions.All.Where(room.Equipment.Contains).ToList(), room.Campus, room.Building, room.Floor),
            Banner = banner == null ? null : new BannerModel(BannerType.Error, banner), Clash = clash,
            EditTime = input.Date == null || !validStart || !validEnd || new[] { "Date", "Start", "End" }.Any(f => ModelState["Input." + f]?.Errors.Count > 0),
            DateText = input.Date is DateOnly d ? BookingDisplay.DateText(d.ToDateTime(TimeOnly.MinValue)) : "",
            TimeText = input.Start is TimeOnly a && input.End is TimeOnly b ? BookingTimeOptions.Value(a) + "–" + BookingTimeOptions.Value(b) : "",
            DateOptions = input.Date is DateOnly chosen ? RoomSearchBuilder.DateOptions(chosen, now)
                : RoomSearchBuilder.WithBlank(RoomSearchBuilder.DateOptions(DateOnly.FromDateTime(now), now)),
            StartOptions = RoomSearchBuilder.TimeOptions(BookingTimeOptions.StartTimes, input.Start),
            EndOptions = RoomSearchBuilder.TimeOptions(BookingTimeOptions.EndTimes, input.End)
        });
    }

    // Capture attempted text before model-binding normalisation; protected snapshots are only navigation data.
    private string Attempted(string field) => ModelState["Input." + field]?.AttemptedValue ?? "";
    private BookingDraft Capture(BookingFormInput input, string purpose, int? bookingId = null) => new(purpose,
        Attempted("Title"), Attempted("Description"), input.RoomId.ToString(CultureInfo.InvariantCulture),
        ModelState["Input.Date"]?.AttemptedValue ?? (input.Date is DateOnly d ? BookingTimeOptions.Value(d) : ""),
        ModelState["Input.Start"]?.AttemptedValue ?? (input.Start is TimeOnly s ? BookingTimeOptions.Value(s) : ""),
        ModelState["Input.End"]?.AttemptedValue ?? (input.End is TimeOnly e ? BookingTimeOptions.Value(e) : ""),
        bookingId?.ToString(CultureInfo.InvariantCulture));
    private void ShowValue(string field, string value) => ModelState.SetModelValue("Input." + field, value, value);

    // My bookings on the tab that lists this booking: Past once it has ended, otherwise Upcoming (plain /Bookings).
    // The split is the repository's own: a booking in progress still counts as upcoming.
    private string ListHrefFor(Booking booking) => ListHref(new BookingListState(
        booking.EndUtc <= DateTime.UtcNow ? BookingTab.Past : BookingTab.Upcoming, Search: null, ThisWeek: false, FiltersOpen: false));

    // A My bookings address for a list state; defaults are left out of the address.
    private string ListHref(BookingListState state) => Url.Action(nameof(Index), "Bookings",
        new RouteValueDictionary(BookingListBuilder.Fields(state).Select(f => new KeyValuePair<string, object?>(f.Key, f.Value))))!;

    // Formatted receipt content is shared by Review and Confirmation. Only known room maps are exposed.
    // bookedBy is the signed-in student on Review and the saved organiser on Confirmation.
    private static BookingReceiptModel Receipt(BookingFormInput input, Room room, string bookedBy)
    {
        var start = input.Date!.Value.ToDateTime(input.Start!.Value);
        var end = input.Date.Value.ToDateTime(input.End!.Value);
        var minutes = (int)(end - start).TotalMinutes;
        var hours = minutes / 60;
        var duration = hours == 0 ? "30 minutes" : $"{hours} {(hours == 1 ? "hour" : "hours")}" + (minutes % 60 == 0 ? "" : " 30 minutes");
        var time = BookingDisplay.TimeRangeText(start, end) + $" ({duration})";
        return new(input.Title, input.Description, room.Name, $"{room.Campus} · {room.Building} · Floor {room.Floor}",
            BookingDisplay.DateText(start), time, start.ToString("ddd, d MMM", CultureInfo.InvariantCulture) + " · " + time,
            bookedBy, FloorPlans.For(room));
    }
}
