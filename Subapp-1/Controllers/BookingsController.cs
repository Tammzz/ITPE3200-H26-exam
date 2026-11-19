using System.Globalization;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.RateLimiting;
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
    private readonly IStudentRepository _students; // Names for the invited students on Add booking details and Check your booking.
    private readonly IParticipantRepository _participants; // The Members tab.
    private readonly IAttendanceRepository _attendanceRecords; // Whether anyone has checked in, which locks the room and time on Edit booking.
    private readonly IMessageService _messages; // The Chat tab: reading, sending, editing and deleting messages.
    private readonly IParticipationService _participation; // The Invitations tab and Invite students on the Members tab.
    private readonly BookingDraftProtection _drafts;
    private readonly ILogger<BookingsController> _logger; // Warning lines for refused requests: ids, result names and counts only.

    public BookingsController(IRoomRepository rooms, IBookingRepository bookings,
        BookingDraftProtection drafts, ILogger<BookingsController> logger, IBookingService bookingService,
        ICurrentStudentService currentStudent, IBookingAccessService access, IAccountService accounts,
        IAttendanceService attendance, IStudentRepository students, IParticipantRepository participants,
        IAttendanceRepository attendanceRecords, IMessageService messages, IParticipationService participation)
    {
        _participation = participation;
        _rooms = rooms;
        _bookings = bookings;
        _students = students;
        _participants = participants;
        _attendanceRecords = attendanceRecords;
        _messages = messages;
        _bookingService = bookingService;
        _currentStudent = currentStudent;
        _access = access;
        _accounts = accounts;
        _attendance = attendance;
        _drafts = drafts;
        _logger = logger;
    }

    /* My bookings (Figma Join a room / my-bookings, my-bookings-past and my-bookings-invitations). The list state lives
       in the address: tab (Upcoming by default, past or invitations) and search. Booking cards open the booking page;
       invitation cards open the invitation preview, and their Decline opens the "Decline invitation?" dialog over
       this tab (decline={bookingId}, Figma invitations-decline-confirm). */
    [HttpGet]
    public async Task<IActionResult> Index(string? tab, string? search, int? decline)
    {
        var state = BookingListBuilder.Read(tab, search);

        // One clock reading splits Upcoming from Past and leaves out expired invitations.
        var nowUtc = DateTime.UtcNow;
        await _attendance.ProcessDueRelease(nowUtc);

        if (await _currentStudent.GetStudentId(User) is not int studentId) return await MissingStudent();
        var bookings = new List<Booking>();
        var invitations = new List<BookingParticipant>();
        if (state.Tab == BookingListTab.Invitations)
        {
            invitations = (await _participation.GetActiveInvitations(studentId, nowUtc, state.Search)).ToList();
        }
        else
        {
            bookings = (await _bookings.GetBookings(new BookingListQuery
            {
                StudentId = studentId,
                Tab = state.BookingTab,
                Search = state.Search,
                NowUtc = nowUtc
            })).ToList();
        }

        var listHref = ListHref(state);
        var clearSearchHref = ListHref(state with { Search = null });
        var count = state.Tab == BookingListTab.Invitations ? invitations.Count : bookings.Count;

        // The dialog only opens for one of the listed invitations; any other id shows the list without it.
        var declining = decline is int declineId ? invitations.FirstOrDefault(i => i.BookingId == declineId) : null;
        var keepHref = declining == null ? null : listHref + $"#decline-{declining.BookingId}";
        if (declining != null) ViewData["ModalOpen"] = true;

        return View(new BookingListViewModel
        {
            Tab = state.Tab,
            Search = state.Search,
            Items = bookings.Select(b => BookingDisplay.ToCard(b, Url.Action(nameof(Details), new { id = b.BookingId })!)).ToList(),
            Invitations = invitations.Select(i => InvitationDisplay.ToCard(i,
                Url.Action("Preview", "Invitations", new { bookingId = i.BookingId })!,
                DeclineDialogHref(state, i.BookingId))).ToList(),
            CountText = state.Tab == BookingListTab.Invitations
                ? BookingListBuilder.CountText(count, state.Search, "invitation", "invitations")
                : BookingListBuilder.CountText(count, state.Search),
            Tabs = new BookingTabsModel(state.Tab,
                ListHref(state with { Tab = BookingListTab.Upcoming }),
                ListHref(state with { Tab = BookingListTab.Past }),
                ListHref(state with { Tab = BookingListTab.Invitations })),
            ClearSearchHref = clearSearchHref,
            Empty = count > 0 ? null
                : BookingListBuilder.EmptyPanel(state, Url.Action("Index", "Rooms")!, clearSearchHref),
            Dialog = declining == null ? null
                : InvitationDisplay.DeclineDialog(declining.Booking, Url.Action("Decline", "Invitations", new { bookingId = declining.BookingId })!, keepHref!),
            CloseHref = keepHref
        });
    }

    // The Invitations tab with the "Decline invitation?" dialog for one invitation, keeping the search.
    private string DeclineDialogHref(BookingListState state, int bookingId)
    {
        var fields = BookingListBuilder.Fields(state).Select(f => new KeyValuePair<string, string?>(f.Key, f.Value)).ToList();
        fields.Add(new("decline", bookingId.ToString(CultureInfo.InvariantCulture)));
        return Url.Action(nameof(Index), "Bookings")! + QueryString.Create(fields);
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
            if (snapshot == null || !snapshot.IsFor(null) || draftReturn is not ("restore" or "selection")) return await DraftUnavailable(roomId: roomId);
            input = snapshot.ToInput();
            if (draftReturn == "selection")
            {
                if (snapshot.Purpose == "return") return await DraftUnavailable(roomId: roomId);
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
        return room == null ? RoomNotFound(input.RoomId) : await Form(input, room);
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

    /* Add and Remove under Invite students. Both post the whole form here, so typed entries survive without
       JavaScript, and the form comes back with the list changed. Nothing is validated except the email being
       added, and nothing is saved: the list travels on as hidden fields until Confirm booking.
       remove is the place in the list of the student to take off; without it, the typed email is added. */
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Invitees([Bind(Prefix = "Input")] BookingFormInput input, int? remove)
    {
        var room = await _rooms.GetById(input.RoomId);
        if (room == null) return RoomNotFound(input.RoomId);
        if (await _currentStudent.GetStudentId(User) is not int studentId) return await MissingStudent();

        // The rest of the form is not checked here, so the binder's messages go. The text fields keep what was typed.
        var title = Attempted("Title");
        var description = Attempted("Description");
        var typed = ModelState["Input.InviteeEmail"]?.AttemptedValue ?? "";
        ModelState.Clear();
        ShowValue("Title", title);
        ShowValue("Description", description);

        if (remove is int index)
        {
            if (index >= 0 && index < input.Invitees.Count)
            {
                var removed = input.Invitees[index];
                input.Invitees.RemoveAt(index);
                ViewData["InviteStatus"] = $"{await StudentLabel(removed)} removed.";
            }
            ShowValue("InviteeEmail", typed);
        }
        else if (!string.IsNullOrWhiteSpace(typed))
        {
            // A refused email stays in the field with its message, so it can be corrected. An added one leaves the field empty.
            var emails = input.Invitees.Append(typed.Trim()).ToList();
            var problems = await _bookingService.CheckInvitees(studentId, emails);
            var error = problems.TryGetValue(emails.Count - 1, out var problem) ? InviteeMessage(problem)
                : 1 + emails.Count > room.Capacity ? SeatsMessage(room.Capacity) : null;
            if (error == null)
            {
                input.Invitees = emails;
                input.InviteeEmail = null;
                ViewData["InviteStatus"] = $"{await StudentLabel(emails[^1])} added.";
            }
            else
            {
                ModelState.AddModelError("Input.InviteeEmail", error);
                ShowValue("InviteeEmail", typed);
            }
        }
        // The page is new after the post, so focus goes back to the email field, ready for the next student.
        ViewData["FocusInvite"] = true;
        return await Form(input, room);
    }

    // Review deliberately does not call Create or reserve availability. It renders directly after validation.
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Review([Bind(Prefix = "Input")] BookingFormInput input)
    {
        var room = await _rooms.GetById(input.RoomId);
        if (room == null) return RoomNotFound(input.RoomId);
        // "Booked by" on the receipt is the signed-in student, who becomes the organiser on Confirm booking.
        if (await _currentStudent.GetStudent(User) is not Student student) return await MissingStudent();
        var banner = Validate(input, out var startUtc, out var endUtc);
        await CheckInviteesOnForm(input, student.StudentId, room);
        if (!ModelState.IsValid)
        {
            // The count only: the messages and the typed values stay out of the log.
            _logger.LogWarning("[BookingsController] Booking review failed validation with {ErrorCount} errors for the RoomId {RoomId}",
                ModelState.ErrorCount, input.RoomId);
            return await Form(input, room, banner);
        }
        /* Only once everything else is right, because the form shows one banner. The service asks the same
           question again when Confirm booking saves, so this check is for showing the problem early. */
        if (await _bookingService.IsOrganiserBusy(student.StudentId, startUtc, endUtc, DateTime.UtcNow))
        {
            _logger.LogWarning("[BookingsController] Booking review refused because the organiser is busy then, for the RoomId {RoomId}", input.RoomId);
            return await Form(input, room, OrganiserBusyMessage, timeRefused: true);
        }
        var payload = _drafts.Protect(Capture(input, "return"));
        var back = Url.Action(nameof(Create), new { draft = payload, draftReturn = "restore" })!;
        ViewData["ActiveNav"] = "Rooms";

        // The extra rows: who can join, the labels when there are any, and the invited students' names.
        var invited = await InviteeNames(input.Invitees);
        var receipt = Receipt(input, room, student.Name) with
        {
            Visibility = BookingDisplay.VisibilityText(input.Visibility),
            Activity = BookingDisplay.ActivityText(input.ActivityProgramme, input.CourseCode),
            Invited = invited.Count == 0 ? null : string.Join(", ", invited.Select(i => i.Name ?? i.Email))
        };
        return View(new BookingReviewViewModel(input, receipt, back));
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
            return await Form(input, room, banner);
        }

        if (await _currentStudent.GetStudentId(User) is not int studentId) return await MissingStudent();
        /* Name stays empty: "Booked by" comes from the organiser's profile, so a deleted account leaves no old name behind.
           The title is saved without spaces around it; the Required rule has already rejected an empty one. */
        var booking = new Booking
        {
            RoomId = input.RoomId, Title = input.Title.Trim(), Description = input.Description,
            StartUtc = startUtc, EndUtc = endUtc, Type = BookingType.StudentBooking,
            Visibility = input.Visibility, ActivityProgramme = input.ActivityProgramme, CourseCode = input.CourseCode,
            OrganiserStudentId = studentId //From the current student, never the form. TryCreateBooking also saves their Joined row.
        };
        // The invitees were checked on Review. The service checks them again, with the seats, in the same transaction as the save.
        var result = await _bookingService.TryCreateBooking(booking, DateTime.UtcNow, input.Invitees);
        // A refused save writes one line with the result's name; a saved booking writes nothing.
        const string refused = "[BookingsController] Booking creation failed with the result {Result} for the RoomId {RoomId}";
        switch (result)
        {
            case ResultsFromBooking.Success:
                return RedirectToAction(nameof(Confirmation), new { id = booking.BookingId });
            case ResultsFromBooking.Clash:
            {
                /* Someone booked the room after Check your booking (Figma booking-unavailable). Book a room opens with
                   the room and time chosen, and what was typed travels as a protected draft, so another room or time
                   leads back to the filled-in form. */
                _logger.LogWarning(refused, result, input.RoomId);
                var time = $"{BookingTimeOptions.Value(input.Start!.Value)}-{BookingTimeOptions.Value(input.End!.Value)}";
                return await SelectionUnavailable("Choose another time or room.",
                    $"{room.Name} is no longer available at {BookingTimeOptions.Value(input.Start.Value)}–{BookingTimeOptions.Value(input.End.Value)}. Nothing was reserved.",
                    new SelectionInput { RoomId = room.RoomId, Date = input.Date is DateOnly day ? BookingTimeOptions.Value(day) : null, Time = time },
                    _drafts.Protect(Capture(input, "change-room")));
            }
            case ResultsFromBooking.NotFoundRoom:
                _logger.LogWarning(refused, result, input.RoomId);
                return NotFound();
            case ResultsFromBooking.InvalidTimeRange:
                // The form rules should stop this first, so a line here points to a gap between them and the repository.
                _logger.LogWarning(refused, result, input.RoomId);
                ModelState.AddModelError("Input.End", $"Choose an end time after {BookingTimeOptions.Value(input.Start!.Value)}.");
                return await Form(input, room, "The end time must be later than the start time.");
            case ResultsFromBooking.InvalidActivity:
                // Also stopped by the form rules first. The labels are shown again with the course marked.
                _logger.LogWarning(refused, result, input.RoomId);
                ModelState.AddModelError("Input.CourseCode", CourseMismatch);
                return await Form(input, room, CheckFields);
            case ResultsFromBooking.InvalidInvitees:
            case ResultsFromBooking.TooManyInvitees:
                /* An email stopped being usable, or seats ran out, after Check your booking. The form comes back with
                   the message beside the student or under the email field. Nothing was saved. */
                _logger.LogWarning(refused, result, input.RoomId);
                await CheckInviteesOnForm(input, studentId, room);
                if (ModelState.IsValid) ModelState.AddModelError("Input.InviteeEmail", SeatsMessage(room.Capacity));
                return await Form(input, room);
            case ResultsFromBooking.OrganiserBusy:
                /* The organiser joined another booking at this time after Check your booking. The room is still
                   free, so this is not Selection no longer valid: Add booking details comes back with everything
                   kept and the date and time open. Nothing was saved. */
                _logger.LogWarning(refused, result, input.RoomId);
                return await Form(input, room, OrganiserBusyMessage, timeRefused: true);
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

    /* The booking page (Figma Manage / organiser-overview, Join a room / members and Join a room / chat): the title
       with the booking's labels, date and room, then the Overview, Members and Chat tabs. The organiser also gets
       Edit booking and Cancel booking on the Overview. Joined and checked-out members read the same page without them.
       tab picks the tab ("members", "chat", or the Overview by default). from=dashboard or from=activities means the
       page was opened from the Dashboard or Join a room: the back link, the last button and the highlighted header item
       then follow it. Anything else counts as My bookings.
       The view shows the "Changes saved" or "Message deleted" toast when TempData holds one, and on the Overview the
       "You joined …" or "You accepted the invitation to …" banner after Join activity or Accept invitation.
       A student who may see the booking but is not a member (a pending invitee, or anyone on a Public booking) gets
       the invitation or activity preview instead of the Overview, and 403 on the Members and Chat tabs. */
    [HttpGet]
    public async Task<IActionResult> Details(int id, string? tab, string? from)
    {
        if (await _currentStudent.GetStudentId(User) is not int studentId) return await MissingStudent();
        if (tab == "chat") return await ChatPage(id, studentId, from, new ChatState());
        // A missed attendance deadline is saved first, so the attendance card shows the release without waiting for the job.
        await _attendance.ProcessDueRelease(DateTime.UtcNow);
        var result = await _access.GetAccess(id, studentId, DateTime.UtcNow);
        var pageTab = tab == "members" ? BookingPageTab.Members : BookingPageTab.Overview;
        var notice = TempData[ActivitiesController.NoticeKey] is string text ? new BannerModel(BannerType.Information, text) : null;
        return result.Access switch
        {
            BookingAccess.Organiser => await DetailsPage(result.Booking!, studentId, canManage: true, pageTab, from, banner: notice),
            BookingAccess.Member => await DetailsPage(result.Booking!, studentId, canManage: false, pageTab, from, banner: notice),
            BookingAccess.Denied when pageTab == BookingPageTab.Overview => await PreviewInstead(id, studentId, from),
            BookingAccess.Denied => BookingDenied(id, result.Access),
            _ => BookingNotFound(id)
        };
    }

    // The preview a non-member gets instead of the Overview: the invitation preview for a pending invitee,
    // the activity preview for anyone else on a Public booking.
    private async Task<IActionResult> PreviewInstead(int id, int studentId, string? from)
    {
        var own = await _participants.FindParticipation(id, studentId);
        return own?.Status == ParticipantStatus.Invited
            ? RedirectToAction("Preview", "Invitations", new { bookingId = id, from = from is "dashboard" or "activities" ? from : null })
            : RedirectToAction("Preview", "Activities", new { id });
    }

    // Cancel confirmation (Figma Manage / cancel-confirm): the Overview with the "Cancel booking?" dialog over it.
    // It has its own address, so it works without JavaScript and the browser's Back closes it. Nothing is cancelled here.
    [HttpGet]
    public async Task<IActionResult> Delete(int id, string? from)
    {
        if (await _currentStudent.GetStudentId(User) is not int studentId) return await MissingStudent();
        var (booking, refusal) = await FindOrganisedBooking(id, studentId);
        return refusal ?? await DetailsPage(booking!, studentId, canManage: true, BookingPageTab.Overview, from, OverviewDialog.Cancel);
    }

    /* Cancel booking in the dialog. The booking must still be the student's own; a second press, or a booking that
       is already gone, answers 404. A cancellation redirects to My bookings, which reads the "Booking cancelled"
       toast once (Post/Redirect/Get), on the tab the booking was listed on. */
    [HttpPost, ActionName(nameof(Delete)), ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id, string? from)
    {
        if (await _currentStudent.GetStudentId(User) is not int studentId) return await MissingStudent();
        var (booking, refusal) = await FindOrganisedBooking(id, studentId);
        if (refusal != null) return refusal;
        var listHref = ListHrefFor(booking!);

        /* The service checks the organiser and the start again inside its transaction, so a booking that started
           or changed organiser after this page loaded is refused, also from a dialog left open. */
        var result = await _bookingService.TryCancelBooking(id, studentId, DateTime.UtcNow);
        const string refused = "[BookingsController] Booking cancellation failed with the result {Result} for the BookingId {BookingId}";
        switch (result)
        {
            case ResultsFromCancellation.Cancelled:
                TempData["Toast"] = "Booking cancelled";
                return LocalRedirect(listHref);
            case ResultsFromCancellation.BookingNotFound:
                // The booking was found a moment ago, so it went in between, for example after a second press.
                _logger.LogWarning(refused, result, id);
                return NotFound();
            case ResultsFromCancellation.AccessDenied:
                // Someone else organises it now: the Access denied page.
                _logger.LogWarning(refused, result, id);
                return StatusCode(StatusCodes.Status403Forbidden);
            case ResultsFromCancellation.AlreadyStarted:
                /* The booking started while the dialog was open. The Overview comes back without Cancel booking,
                   with a banner that says why (409, so the answer is not mistaken for a success). */
                _logger.LogWarning(refused, result, id);
                Response.StatusCode = StatusCodes.Status409Conflict;
                return await DetailsPage(booking!, studentId, canManage: true, BookingPageTab.Overview, from,
                    banner: new BannerModel(BannerType.Error, "This booking has started, so it can't be cancelled."));
            default:
                throw new InvalidOperationException("Unexpected booking cancellation result.");
        }
    }

    // TempData keys for the attendance pages: the toast above the attendance card, and the new organiser's name
    // after a check-out handed the booking over ("Jonas Larsen is now the organiser.").
    private const string AttendanceToastKey = "AttendanceToast";
    private const string HandedOverToKey = "HandedOverTo";

    // A page left open after something changed (a second press, or a check-out in another tab). Nothing was saved.
    private const string OutOfDate = "This page was out of date, so nothing changed.";

    // The dialogs the Overview can open over itself, each from its own address.
    private enum OverviewDialog
    {
        None,
        Cancel,
        CheckOut,
        End
    }

    /* Check in from the attendance card (Figma Attend / checkin-open, waiting, checked-in, checkin-refused).
       The attendance service checks membership, the time, the room and the ending again in one transaction.
       A check-in opens the Overview with "You checked in" (Post/Redirect/Get). A refusal shows the Overview again
       with status 409, which saves nothing. */
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> CheckIn(int id, string? from)
    {
        if (await _currentStudent.GetStudentId(User) is not int studentId) return await MissingStudent();
        var (booking, _, refusal) = await FindMemberBooking(id, studentId);
        if (refusal != null) return refusal;

        var result = await _attendance.TryCheckIn(id, studentId, DateTime.UtcNow);
        const string refused = "[BookingsController] Check-in refused with the result {Result} for the BookingId {BookingId}";
        switch (result)
        {
            case AttendanceCheckResult.Success:
                TempData[AttendanceToastKey] = "You checked in";
                return LocalRedirect(DetailsHref(id, from));
            case AttendanceCheckResult.AlreadyCheckedIn:
                // A second press: the first one already checked the student in.
                return LocalRedirect(DetailsHref(id, from));
            case AttendanceCheckResult.RoomOccupied:
                _logger.LogWarning(refused, result, id);
                return await OverviewRefused(id, studentId, from,
                    $"You can’t check in yet. {booking!.Room.Name} is still in use. Try again when the room is free.");
            case AttendanceCheckResult.TooEarly:
                // Check in only shows once check-in opens, so only a page left open from earlier gets here.
                _logger.LogWarning(refused, result, id);
                return await OverviewRefused(id, studentId, from, $"Check-in opens at {AttendanceDisplay.Time(AttendanceDisplay.CheckInOpensUtc(booking!))}.");
            case AttendanceCheckResult.BookingClosed:
                // Ended or released meanwhile: the card says so.
                _logger.LogWarning(refused, result, id);
                return await OverviewRefused(id, studentId, from, null);
            case AttendanceCheckResult.NotMember:
                // A former member pressing Check in on an old page. Rejoin is on the card now.
                _logger.LogWarning(refused, result, id);
                return await OverviewRefused(id, studentId, from, OutOfDate);
            case AttendanceCheckResult.BookingNotFound:
                return BookingNotFound(id);
            default:
                throw new InvalidOperationException("Unexpected check-in result.");
        }
    }

    /* Check out confirmation (Figma Attend / checkout-confirm and checkout-ends-confirm): the Overview with the dialog
       over it. attendanceId is the check-in the card showed. If it is no longer open (the student checked out in
       another tab, or the booking ended), the Overview opens without the dialog and shows where they are now. */
    [HttpGet]
    public async Task<IActionResult> CheckOut(int id, int? attendanceId, string? from)
    {
        if (await _currentStudent.GetStudentId(User) is not int studentId) return await MissingStudent();
        await _attendance.ProcessDueRelease(DateTime.UtcNow);
        var (booking, isOrganiser, refusal) = await FindMemberBooking(id, studentId);
        if (refusal != null) return refusal;

        var own = await _participants.FindParticipation(id, studentId);
        var open = own == null ? null : await _attendanceRecords.FindOpenAttendance(own.BookingParticipantId);
        if (open == null || open.BookingAttendanceId != attendanceId) return LocalRedirect(DetailsHref(id, from));
        return await DetailsPage(booking!, studentId, isOrganiser, BookingPageTab.Overview, from, OverviewDialog.CheckOut,
            attendanceId: open.BookingAttendanceId);
    }

    /* Check out in the dialog. The service closes only the attendance record the page showed, so an old request
       cannot close a later check-in. In the same transaction it hands the booking over when the organiser leaves,
       or ends it when fewer than 2 members stay checked in. Opens the Overview with "You checked out". */
    [HttpPost, ActionName(nameof(CheckOut)), ValidateAntiForgeryToken]
    public async Task<IActionResult> CheckOutConfirmed(int id, int attendanceId, string? from)
    {
        if (await _currentStudent.GetStudentId(User) is not int studentId) return await MissingStudent();
        var (booking, _, refusal) = await FindMemberBooking(id, studentId);
        if (refusal != null) return refusal;

        var result = await _attendance.TryCheckOut(id, studentId, attendanceId, DateTime.UtcNow);
        const string refused = "[BookingsController] Check-out refused with the result {Result} for the BookingId {BookingId}";
        switch (result)
        {
            case AttendanceCheckResult.Success:
                TempData[AttendanceToastKey] = "You checked out";
                // After a handover the checked-out card names the new organiser once.
                if (booking!.OrganiserStudentId == studentId
                    && (await _bookings.FindBookingWithOrganiser(id))?.OrganiserStudent is { } organiser
                    && organiser.StudentId != studentId)
                    TempData[HandedOverToKey] = organiser.Name;
                return LocalRedirect(DetailsHref(id, from));
            case AttendanceCheckResult.NoOpenAttendance:
            case AttendanceCheckResult.NotMember:
                // A second press, or a page that showed an earlier check-in.
                _logger.LogWarning(refused, result, id);
                return await OverviewRefused(id, studentId, from, OutOfDate);
            case AttendanceCheckResult.BookingClosed:
                _logger.LogWarning(refused, result, id);
                return await OverviewRefused(id, studentId, from, null);
            case AttendanceCheckResult.BookingNotFound:
                return BookingNotFound(id);
            default:
                throw new InvalidOperationException("Unexpected check-out result.");
        }
    }

    /* Rejoin from the checked-out card (Figma Attend / checked-out and rejoined). TryJoinBooking puts the former
       member back on the same row with a new join time, after the same seat, overlap and ending checks as joining.
       Opens the Overview with "You rejoined", where Check in is on the card again. */
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Rejoin(int id, string? from)
    {
        if (await _currentStudent.GetStudentId(User) is not int studentId) return await MissingStudent();
        var (_, _, refusal) = await FindMemberBooking(id, studentId);
        if (refusal != null) return refusal;

        var result = await _participation.TryJoinBooking(id, studentId, DateTime.UtcNow);
        const string refused = "[BookingsController] Rejoin refused with the result {Result} for the BookingId {BookingId}";
        switch (result)
        {
            case ResultsFromParticipation.Rejoined:
            case ResultsFromParticipation.Joined:
                TempData[AttendanceToastKey] = "You rejoined";
                return LocalRedirect(DetailsHref(id, from));
            case ResultsFromParticipation.AlreadyMember:
            case ResultsFromParticipation.AlreadyInvited:
                // A second press: the first one already rejoined.
                return LocalRedirect(DetailsHref(id, from));
            case ResultsFromParticipation.Full:
                _logger.LogWarning(refused, result, id);
                return await OverviewRefused(id, studentId, from, "The room is full. The last available seat has been taken.");
            case ResultsFromParticipation.Conflict:
                _logger.LogWarning(refused, result, id);
                return await OverviewRefused(id, studentId, from, "You have another joined booking at this time. Check out of it first, then rejoin.");
            case ResultsFromParticipation.BookingClosed:
                _logger.LogWarning(refused, result, id);
                return await OverviewRefused(id, studentId, from, null);
            case ResultsFromParticipation.AccessDenied:
                return BookingDenied(id, BookingAccess.Denied);
            case ResultsFromParticipation.BookingNotFound:
                return BookingNotFound(id);
            default:
                throw new InvalidOperationException("Unexpected rejoin result.");
        }
    }

    /* End booking confirmation (Figma Attend / end-confirm): the Overview with the dialog over it. Organiser only,
       once the booking has started and while it has not ended. Otherwise the Overview opens without the dialog
       (before the start it offers Cancel booking instead). */
    [HttpGet]
    public async Task<IActionResult> End(int id, string? from)
    {
        if (await _currentStudent.GetStudentId(User) is not int studentId) return await MissingStudent();
        var nowUtc = DateTime.UtcNow;
        await _attendance.ProcessDueRelease(nowUtc);
        var (booking, refusal) = await FindOrganisedBooking(id, studentId);
        if (refusal != null) return refusal;
        if (booking!.StartUtc > nowUtc || !ParticipationRules.IsOpen(booking, nowUtc)) return LocalRedirect(DetailsHref(id, from));
        return await DetailsPage(booking, studentId, canManage: true, BookingPageTab.Overview, from, OverviewDialog.End);
    }

    /* End booking in the dialog. The service checks the organiser, the start and the ending again in its transaction,
       then closes every open attendance record and removes pending invitations. Opens the Overview with "Booking ended". */
    [HttpPost, ActionName(nameof(End)), ValidateAntiForgeryToken]
    public async Task<IActionResult> EndConfirmed(int id, string? from)
    {
        if (await _currentStudent.GetStudentId(User) is not int studentId) return await MissingStudent();
        var (_, refusal) = await FindOrganisedBooking(id, studentId);
        if (refusal != null) return refusal;

        var result = await _attendance.TryEndBooking(id, studentId, DateTime.UtcNow);
        const string refused = "[BookingsController] End booking refused with the result {Result} for the BookingId {BookingId}";
        switch (result)
        {
            case AttendanceEndResult.Ended:
                TempData[AttendanceToastKey] = "Booking ended";
                return LocalRedirect(DetailsHref(id, from));
            case AttendanceEndResult.AlreadyEnded:
            case AttendanceEndResult.BookingClosed:
                _logger.LogWarning(refused, result, id);
                return await OverviewRefused(id, studentId, from, null);
            case AttendanceEndResult.NotStarted:
                // End booking only shows after the start, so only a page left open from earlier gets here. Cancel is the way out.
                _logger.LogWarning(refused, result, id);
                return await OverviewRefusedWithBanner(id, studentId, from, new BannerModel(BannerType.Error,
                    "This booking hasn’t started yet, so you can’t end it. Cancel it instead.")
                {
                    LinkText = "Cancel it",
                    LinkHref = Url.Action(nameof(Delete), new { id, from = FromValue(from) })
                });
            case AttendanceEndResult.AccessDenied:
                // The organiser handed the booking over after this page loaded.
                _logger.LogWarning(refused, result, id);
                return StatusCode(StatusCodes.Status403Forbidden);
            case AttendanceEndResult.BookingNotFound:
                return BookingNotFound(id);
            default:
                throw new InvalidOperationException("Unexpected end booking result.");
        }
    }

    /* The booking for the attendance actions: the organiser's or a member's (including a former member, who may rejoin).
       404 when the booking is hidden from this student, 403 for anyone else who can see it. */
    private async Task<(Booking? Booking, bool IsOrganiser, IActionResult? Refusal)> FindMemberBooking(int id, int studentId)
    {
        var result = await _access.GetAccess(id, studentId, DateTime.UtcNow);
        return result.Access switch
        {
            BookingAccess.Organiser => (result.Booking, true, null),
            BookingAccess.Member => (result.Booking, false, null),
            BookingAccess.Hidden => (null, false, BookingNotFound(id)),
            _ => (null, false, BookingDenied(id, result.Access))
        };
    }

    /* The Overview again after a refused attendance action, with status 409 so it is not mistaken for a success.
       The booking is read again, because a refusal often means it ended or changed organiser in the meantime. */
    private Task<IActionResult> OverviewRefused(int id, int studentId, string? from, string? message) =>
        OverviewRefusedWithBanner(id, studentId, from, message == null ? null : new BannerModel(BannerType.Error, message));

    private async Task<IActionResult> OverviewRefusedWithBanner(int id, int studentId, string? from, BannerModel? banner)
    {
        var access = await _access.GetAccess(id, studentId, DateTime.UtcNow);
        if (access.Access == BookingAccess.Hidden) return BookingNotFound(id);
        if (access.Access == BookingAccess.Denied) return BookingDenied(id, access.Access);
        Response.StatusCode = StatusCodes.Status409Conflict;
        return await DetailsPage(access.Booking!, studentId, access.Access == BookingAccess.Organiser,
            BookingPageTab.Overview, from, banner: banner);
    }

    // Only the Dashboard and Join a room are kept as where the booking page was opened from; anything else is My bookings.
    private static string? FromValue(string? from) => from is "dashboard" or "activities" ? from : null;

    private string DetailsHref(int id, string? from) => Url.Action(nameof(Details), new { id, from = FromValue(from) })!;

    /* The page behind Details, the Overview dialogs and the chat pages: the same booking and content, with or without
       a dialog. canManage is true for the organiser only, and adds Edit booking, Cancel booking and End booking while
       they apply. overviewDialog opens Cancel booking, Check out (for the record attendanceId) or End booking over the
       Overview. chat is only passed for the Chat tab: the chat from the message service (null when it could not be
       loaded) and what the chat pages add to it (kept text, an error, the message being edited or deleted). */
    private async Task<ViewResult> DetailsPage(Booking booking, int studentId, bool canManage, BookingPageTab tab,
        string? from, OverviewDialog overviewDialog = OverviewDialog.None, BannerModel? banner = null,
        (BookingChat? Chat, ChatState State)? chat = null, InviteState? invite = null, int? attendanceId = null)
    {
        var nowUtc = DateTime.UtcNow;
        // Stored times are UTC; every text on the page is campus time.
        var start = CampusTimeConversion.TryToConvertToCampusTime(booking.StartUtc);
        var end = CampusTimeConversion.TryToConvertToCampusTime(booking.EndUtc);
        var room = booking.Room;
        var location = $"{room.Campus} · {room.Building} · Floor {room.Floor}";
        var dateTime = $"{BookingDisplay.DateText(start)} · {BookingDisplay.TimeRangeText(start, end)}";

        /* Under the title: the programme with the graduation cap, the course with an empty icon space so it lines up
           with the programme, the date and time, and the room. Labels the booking doesn't have are left out. */
        var rows = new List<InfoRowModel>();
        if (booking.ActivityProgramme != null) rows.Add(new("programme", $"Programme: {booking.ActivityProgramme}"));
        if (booking.CourseCode != null) rows.Add(new("", $"Course: {BookingDisplay.CourseText(booking.CourseCode)}"));
        rows.Add(new("date-and-time", dateTime));
        rows.Add(new("room", $"Room {room.Name}"));

        // Where the page was opened from: the back link, the last button and the highlighted header item
        // (Dashboard, Join a room or My bookings).
        var (back, backButton, activeNav) = from switch
        {
            "dashboard" => (new BackLinkModel("Dashboard", Url.Action("Index", "Home")!), "Back to dashboard", "Home"),
            "activities" => (new BackLinkModel("Join a room", Url.Action("Index", "Activities")!), "Back to activities", "Activities"),
            _ => (new BackLinkModel("My bookings", ListHrefFor(booking)), "Back to My bookings", "Bookings")
        };
        ViewData["ActiveNav"] = activeNav;
        var fromValue = from is "dashboard" or "activities" ? from : null;

        // Edit booking until the booking ends (text and visibility stay editable after the start); Cancel booking only before it starts.
        var ended = ParticipationRules.EffectiveEndUtc(booking) <= nowUtc;
        var started = booking.StartUtc <= nowUtc;

        /* The attendance card on the Overview (Figma Booking / Attendance status). The Check out dialog reads the same
           attendance records, so it describes what the card showed. The new organiser's name is shown once, right
           after a check-out that handed the booking over; under a dialog it is left unread. */
        var records = new List<BookingAttendance>();
        AttendanceCardModel? attendanceCard = null;
        if (tab == BookingPageTab.Overview)
        {
            var own = await _participants.FindParticipation(booking.BookingId, studentId);
            records = (await _attendanceRecords.GetAttendanceForBooking(booking.BookingId)).ToList();
            var links = new AttendanceDisplay.CardLinks(
                Url.Action(nameof(CheckIn), new { id = booking.BookingId, from = fromValue })!,
                recordId => Url.Action(nameof(CheckOut), new { id = booking.BookingId, attendanceId = recordId, from = fromValue })!,
                Url.Action(nameof(Rejoin), new { id = booking.BookingId, from = fromValue })!);
            var handedOverTo = overviewDialog == OverviewDialog.None ? TempData[HandedOverToKey] as string : null;
            attendanceCard = AttendanceDisplay.Card(booking, studentId, own, records, nowUtc, links, handedOverTo);
        }

        /* The Overview's dialogs (Figma Panel / Message, Type=Dialog): the booking in two lines, what the action does,
           then the action as a POST form with the antiforgery token and a link back. The link back opens the page at
           the button that opened the dialog, where the student was, and Escape goes there too. */
        var overviewHref = Url.Action(nameof(Details), new { id = booking.BookingId, from = fromValue })!;
        string[] bookingLines = [$"{booking.Title} · {room.Name}", dateTime];
        MessagePanelModel? dialog = null;
        string? closeHref = null;
        switch (overviewDialog)
        {
            case OverviewDialog.Cancel:
                closeHref = overviewHref + "#cancel-booking";
                dialog = new MessagePanelModel(MessagePanelType.Dialog, "Cancel booking?",
                    "This removes the booking and its chat for everyone. Members and invited students lose their seats.")
                {
                    TitleId = "cancel-dialog-title",
                    FocusTitle = true,
                    Details = bookingLines,
                    PrimaryAction = new MessageActionModel("Cancel booking", Url.Action(nameof(Delete), new { id = booking.BookingId, from = fromValue })!, IsPost: true),
                    SecondaryAction = new MessageActionModel("Keep booking", closeHref)
                };
                break;
            case OverviewDialog.CheckOut:
                // The post names the attendance record the page showed (Figma checkout-confirm, checkout-ends-confirm).
                var preview = AttendanceDisplay.CheckOut(booking, studentId, records);
                closeHref = overviewHref + "#check-out";
                dialog = new MessagePanelModel(MessagePanelType.Dialog, preview.Title, preview.Description)
                {
                    TitleId = "check-out-title",
                    FocusTitle = true,
                    Details = preview.ShowsBooking ? bookingLines : [],
                    PrimaryAction = new MessageActionModel(preview.ActionLabel,
                        Url.Action(nameof(CheckOut), new { id = booking.BookingId, attendanceId, from = fromValue })!, IsPost: true),
                    SecondaryAction = new MessageActionModel("Stay checked in", closeHref)
                };
                break;
            case OverviewDialog.End:
                closeHref = overviewHref + "#end-booking";
                dialog = new MessagePanelModel(MessagePanelType.Dialog, "End booking?",
                    "Everyone still here is checked out and the room is freed for others. Pending invitations expire.")
                {
                    TitleId = "end-dialog-title",
                    FocusTitle = true,
                    Details = bookingLines,
                    PrimaryAction = new MessageActionModel("End booking", Url.Action(nameof(End), new { id = booking.BookingId, from = fromValue })!, IsPost: true),
                    SecondaryAction = new MessageActionModel("Keep booking", closeHref)
                };
                break;
        }

        // "Delete message?" over the Chat tab. Keep message goes back to the message, which then gets focus.
        if (chat is { Chat: { } loaded, State.DeletingId: int deletingId }
            && loaded.Messages.FirstOrDefault(m => m.MessageId == deletingId) is { } deleting)
        {
            closeHref = ChatHref(booking.BookingId, fromValue) + $"#message-{deletingId}";
            dialog = new MessagePanelModel(MessagePanelType.Dialog, "Delete message?", "This removes the message for everyone in this booking.")
            {
                TitleId = "delete-message-title",
                FocusTitle = true,
                // The message in quotes, one detail line per line of the message.
                Details = $"“{deleting.Content}”".Split('\n'),
                PrimaryAction = new MessageActionModel("Delete message",
                    Url.Action(nameof(DeleteMessage), new { id = booking.BookingId, messageId = deletingId, from = fromValue })!, IsPost: true),
                SecondaryAction = new MessageActionModel("Keep message", closeHref)
            };
        }

        var equipment = EquipmentOptions.All.Where(room.Equipment.Contains);
        return View("Details", new BookingDetailsModel(
            booking.BookingId,
            booking.Title,
            back,
            new InfoListModel(rows) { Compact = true, Dividers = false },
            tab,
            Url.Action(nameof(Details), new { id = booking.BookingId, from = fromValue })!,
            Url.Action(nameof(Details), new { id = booking.BookingId, tab = "members", from = fromValue })!,
            ChatHref(booking.BookingId, fromValue))
        {
            About = string.IsNullOrWhiteSpace(booking.Description) ? null : booking.Description,
            RoomInformation = string.Join(" · ", equipment.Prepend($"{room.Capacity} {(room.Capacity == 1 ? "seat" : "seats")}")),
            Directions = new FloorPlanModel(room.Name, location, FloorPlans.For(room)) { HeadingOutside = true },
            Attendance = attendanceCard,
            EditHref = canManage && !ended ? Url.Action(nameof(Edit), new { id = booking.BookingId }) : null,
            CancelHref = canManage && !started ? Url.Action(nameof(Delete), new { id = booking.BookingId, from = fromValue }) : null,
            // End booking replaces Cancel booking once the booking has started, until it ends.
            EndHref = canManage && started && !ended ? Url.Action(nameof(End), new { id = booking.BookingId, from = fromValue }) : null,
            Members = tab == BookingPageTab.Members ? await MembersTab(booking, studentId, backButton, back.Href, nowUtc, canManage && !ended ? invite ?? new InviteState() : null, fromValue) : null,
            Chat = tab == BookingPageTab.Chat && chat is { } chatTab ? ChatTab(booking.BookingId, chatTab.Chat, chatTab.State, backButton, back.Href, fromValue) : null,
            /* Members end the Overview with the back button while the attendance card has no action (Figma Join a room /
               joined). With Check in, Check out or Rejoin on the card there is none (Attend / checked-out, rejoined,
               member-checked-in). The organiser has Edit booking with Cancel or End booking there instead. */
            BackButton = canManage || attendanceCard?.Action != null ? null : new BackLinkModel(backButton, back.Href),
            Dialog = dialog,
            CloseHref = closeHref,
            Banner = banner
        });
    }

    /* The Members tab (Figma Join a room / members and organiser-members): the seats taken, the joined members
       with the organiser first, then the invitations that still hold a seat, with their names (spec 05).
       Checked-out members and expired invitations hold no seat and are not listed. A deleted account's row has
       no student and is left out too. invite is null except for the organiser of a booking that has not ended, who gets
       the Invite students block under the invitations (Figma organiser-members), with what was typed and its error. */
    private async Task<BookingMembersModel> MembersTab(Booking booking, int studentId, string backLabel, string backHref,
        DateTime nowUtc, InviteState? invite, string? from)
    {
        var rows = (await _participants.GetParticipantsForBooking(booking.BookingId)).Where(p => p.Student != null).ToList();
        var seats = rows.Count(p => ParticipationRules.HoldsSeat(p, booking, nowUtc));

        // The student's own row says so: "Organiser · You" for the organiser, just "You" for a member (as in Figma).
        MemberRowModel Row(BookingParticipant p, string role, string status) =>
            new(Initials(p.Student!.Name), p.Student.Name,
                p.StudentId != studentId ? role : role == "Member" ? "You" : $"{role} · You", status);

        var joined = rows.Where(p => p.Status == ParticipantStatus.Joined)
            .OrderBy(p => p.StudentId != booking.OrganiserStudentId)
            .Select(p => Row(p, p.StudentId == booking.OrganiserStudentId ? "Organiser" : "Member", "Joined"))
            .ToList();
        var invited = rows.Where(p => p.Status == ParticipantStatus.Invited && !ParticipationRules.IsExpiredInvitation(p, booking, nowUtc))
            .Select(p => Row(p, "Seat reserved", "Pending"))
            .ToList();
        return new BookingMembersModel($"{seats} of {booking.Room.Capacity} seats reserved", joined, invited, backLabel, backHref)
        {
            Invite = invite == null ? null
                : new InviteBlockModel(Url.Action(nameof(InviteStudent), new { id = booking.BookingId, from })!, invite.Email, invite.Error,
                    Url.Action(nameof(InviteSuggestions), new { bookingId = booking.BookingId })!)
        };
    }

    // What the Members tab adds to the Invite students block after a refused invitation: the typed email and the message.
    private sealed record InviteState(string? Email = null, string? Error = null);

    /* Invite students on the Members tab (Figma Join a room / organiser-members-invite-error and -invite-sent).
       Only the organiser, while the booking has not ended. The email is checked here first, then the service checks
       the organiser, the ending, the student, an existing row and the seats in one transaction. An invitation opens
       the Members tab again with "Invitation sent" and the new Pending row (Post/Redirect/Get). A refused one shows
       the tab with the message under the field and the email kept. */
    [HttpPost("Bookings/{id:int}/Invitations"), ValidateAntiForgeryToken]
    public async Task<IActionResult> InviteStudent(int id, [Bind(Prefix = "Invite")] InviteInput input, string? from)
    {
        if (await _currentStudent.GetStudentId(User) is not int studentId) return await MissingStudent();
        var (booking, refusal) = await FindOrganisedBooking(id, studentId);
        if (refusal != null) return refusal;

        var email = input.Email?.Trim() ?? "";
        async Task<IActionResult> Refused(string message) =>
            await DetailsPage(booking!, studentId, canManage: true, BookingPageTab.Members, from, invite: new InviteState(input.Email, message));

        if (email.Length == 0) return await Refused("Enter the student’s email address.");
        if (AccountFields.EmailFormatError(email) is string formatError) return await Refused(formatError);

        var result = await _participation.TryInviteStudent(id, studentId, email, DateTime.UtcNow);
        const string refused = "[BookingsController] Invitation refused with the result {Result} for the BookingId {BookingId}";
        switch (result)
        {
            case ResultsFromParticipation.Invited:
                TempData["Toast"] = "Invitation sent";
                return LocalRedirect(Url.Action(nameof(Details), new { id, tab = "members", from = from is "dashboard" or "activities" ? from : null })!);
            case ResultsFromParticipation.AlreadyMember:
            case ResultsFromParticipation.AlreadyInvited:
                _logger.LogWarning(refused, result, id);
                return await Refused("This student is already in this booking.");
            case ResultsFromParticipation.StudentNotFound:
                _logger.LogWarning(refused, result, id);
                return await Refused("No student uses this email.");
            case ResultsFromParticipation.Full:
                _logger.LogWarning(refused, result, id);
                return await Refused("The room is full.");
            case ResultsFromParticipation.BookingClosed:
                // The booking ended while the tab was open. The tab comes back without the block, with a banner (409).
                _logger.LogWarning(refused, result, id);
                Response.StatusCode = StatusCodes.Status409Conflict;
                var ended = await _access.GetAccess(id, studentId, DateTime.UtcNow);
                return ended.Booking == null ? BookingNotFound(id)
                    : await DetailsPage(ended.Booking, studentId, canManage: true, BookingPageTab.Members, from,
                        banner: new BannerModel(BannerType.Error, "This booking has ended, so you can’t invite anyone."));
            case ResultsFromParticipation.AccessDenied:
                return BookingDenied(id, BookingAccess.Denied);
            case ResultsFromParticipation.BookingNotFound:
                return BookingNotFound(id);
            default:
                throw new InvalidOperationException("Unexpected invitation result.");
        }
    }

    /* Student suggestions under Invite students (Figma Book / invite-search). site.js asks for them after a pause in
       typing and shows the returned list as the menu under the field. Add booking details sends the emails already on
       its list. The Members tab sends its booking, which must be the student's own: 404 when it is hidden from them,
       403 otherwise, as for Invite students. Choosing a student only fills in the email, so Add and Invite still
       check the student when they save. The typed text is never logged, only the number of students found.
       A signed-out request gets 401 instead of the Sign in page, because the script expects a list. */
    [HttpGet("Bookings/InviteSuggestions"), AllowAnonymous, EnableRateLimiting(InviteSuggestionLimits.Policy)]
    public async Task<IActionResult> InviteSuggestions(string? q, int? bookingId, [FromQuery(Name = "added")] string[]? added)
    {
        if (User.Identity?.IsAuthenticated != true || await _currentStudent.GetStudentId(User) is not int studentId)
            return Unauthorized();
        if (bookingId is int id)
        {
            var (_, refusal) = await FindOrganisedBooking(id, studentId);
            if (refusal != null) return refusal;
        }

        var students = await _participation.SuggestInvitees(studentId, bookingId, q, added ?? [], DateTime.UtcNow);
        _logger.LogInformation("[BookingsController] Invite suggestions found {Count} students", students.Count);
        return PartialView("_StudentSuggestions", new StudentSuggestionsModel(q?.Trim() ?? "", students));
    }

    // The avatar letters: the first letters of the first and last name ("Miya Cruz" gives "MC").
    private static string Initials(string name)
    {
        var parts = name.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        return parts.Length == 0 ? "" : string.Concat(parts[0][0], parts.Length > 1 ? parts[^1][0].ToString() : "").ToUpperInvariant();
    }

    /* What the chat pages add to the Chat tab: the composer text kept after a refused message and its error,
       the own message being edited with its text and error, or the message under the "Delete message?" dialog. */
    private sealed record ChatState(string? Text = null, string? Error = null,
        int? EditingId = null, string? EditText = null, string? EditError = null, int? DeletingId = null);

    // The Chat tab's own address. Send, Edit and Delete come back here.
    private string ChatHref(int bookingId, string? from) =>
        Url.Action(nameof(Details), new { id = bookingId, tab = "chat", from = from is "dashboard" or "activities" ? from : null })!;

    /* The booking page on its Chat tab (Figma Join a room / chat* and Chat / *). Two checks run first:
       the booking page access (404 when the booking is hidden, 403 for a pending invitee or a non-member),
       then the chat access from the message service, which also saves a release that is due.
       If the messages can't be loaded, the tab shows "We couldn't load messages" with Try again (500).
       The edit and delete pages also need the message: 404 when it is not in this booking, 403 when it is someone
       else's, and the plain chat when the student can no longer write (its banner says why). */
    private async Task<IActionResult> ChatPage(int id, int studentId, string? from, ChatState state)
    {
        var nowUtc = DateTime.UtcNow;
        var access = await _access.GetAccess(id, studentId, nowUtc);
        if (access.Access == BookingAccess.Hidden) return BookingNotFound(id);
        if (access.Access == BookingAccess.Denied) return BookingDenied(id, access.Access);

        BookingChat? chat = null;
        try
        {
            chat = await _messages.GetChat(id, studentId, nowUtc);
        }
        catch (Exception e)
        {
            /* Only this read is caught, because the tab has a designed load error. GetChat's transaction is
               rolled back, so nothing was saved. Writes are not caught: they go to Something went wrong. */
            _logger.LogError(e, "[BookingsController] Chat failed to load for the BookingId {BookingId}", id);
            Response.StatusCode = StatusCodes.Status500InternalServerError;
        }

        if (chat != null)
        {
            // The service and the access check agree, so this only happens when the access changed in between.
            if (chat.Access == ChatAccess.Hidden) return BookingNotFound(id);
            if (!chat.CanRead) return ChatDenied(id, chat.Access.ToString());

            if ((state.EditingId ?? state.DeletingId) is int messageId)
            {
                var message = chat.Messages.FirstOrDefault(m => m.MessageId == messageId);
                if (message == null)
                {
                    _logger.LogWarning("[BookingsController] Message {MessageId} not found in the BookingId {BookingId}", messageId, id);
                    return NotFound();
                }
                if (!chat.CanWrite) return LocalRedirect(ChatHref(id, from));
                if (!chat.CanChange(message)) return ChatDenied(id, "NotAuthor");
            }
        }

        return await DetailsPage(access.Booking!, studentId, canManage: access.Access == BookingAccess.Organiser,
            BookingPageTab.Chat, from, chat: (chat, state));
    }

    // 403 for the chat pages. The log names the reason, not the student.
    private StatusCodeResult ChatDenied(int bookingId, string reason)
    {
        _logger.LogWarning("[BookingsController] Chat access denied as {Reason} for the BookingId {BookingId}", reason, bookingId);
        return StatusCode(StatusCodes.Status403Forbidden);
    }

    /* The Chat tab's content. chat is null when the messages could not be loaded. The composer and the edit form
       only appear while the student can write, and Edit and Delete only on their own messages. */
    private BookingChatModel ChatTab(int bookingId, BookingChat? chat, ChatState state, string backLabel, string backHref, string? from)
    {
        var chatHref = ChatHref(bookingId, from);
        var model = new BookingChatModel(backLabel, backHref) { ChatHref = chatHref };
        if (chat == null) return model;

        var editing = chat.CanWrite && state.EditingId is int editingId
            ? chat.Messages.FirstOrDefault(m => m.MessageId == editingId && chat.CanChange(m))
            : null;
        return model with
        {
            Days = ChatBuilder.Days(chat,
                messageId => Url.Action(nameof(EditMessage), new { id = bookingId, messageId, from })!,
                messageId => Url.Action(nameof(DeleteMessage), new { id = bookingId, messageId, from })!),
            EmptyDescription = chat.CanWrite ? ChatBuilder.EmptyCanWrite : ChatBuilder.EmptyReadOnly,
            Banner = ChatBuilder.ReadOnlyBanner(chat.Access),
            Composer = chat.CanWrite
                ? new ChatComposerModel(Url.Action(nameof(SendMessage), new { id = bookingId, from })!, state.Text, state.Error)
                : null,
            // A refused edit keeps what was typed, even when that was nothing; otherwise the form starts with the saved text.
            Editing = editing == null ? null
                : new ChatEditModel(editing.MessageId,
                    Url.Action(nameof(EditMessage), new { id = bookingId, messageId = editing.MessageId, from })!,
                    chatHref + $"#message-{editing.MessageId}",
                    state.EditError != null ? state.EditText : editing.Content,
                    state.EditError)
        };
    }

    /* Send (Figma Chat / chat-typed and chat-sent). The text is checked by the input model, then again by the service,
       which also checks the access and saves with the server time. A sent message opens the chat again with the
       composer focused (Post/Redirect/Get). Blank or too long text comes back under the composer, kept as typed. */
    [HttpPost("Bookings/{id:int}/Messages"), ValidateAntiForgeryToken]
    public async Task<IActionResult> SendMessage(int id, [Bind(Prefix = ChatMessageInput.Prefix)] ChatMessageInput input, string? from)
    {
        if (await _currentStudent.GetStudentId(User) is not int studentId) return await MissingStudent();
        if (!ModelState.IsValid)
            return await ChatPage(id, studentId, from, new ChatState(Text: input.Content, Error: ContentError(input)));

        var result = await _messages.TrySendMessage(id, studentId, input.Content, DateTime.UtcNow);
        return result switch
        {
            ResultsFromMessage.Sent => LocalRedirect(ChatHref(id, from) + "#chat-message"),
            ResultsFromMessage.Blank or ResultsFromMessage.TooLong =>
                await ChatPage(id, studentId, from, new ChatState(Text: input.Content, Error: TextError(result))),
            _ => await MessageRefused(id, studentId, from, result)
        };
    }

    // Edit in a menu opens this address: the chat with the message's edit form in its place (Figma chat-editing).
    [HttpGet("Bookings/{id:int}/Messages/{messageId:int}/Edit")]
    public async Task<IActionResult> EditMessage(int id, int messageId, string? from)
    {
        if (await _currentStudent.GetStudentId(User) is not int studentId) return await MissingStudent();
        return await ChatPage(id, studentId, from, new ChatState(EditingId: messageId));
    }

    /* Save on the edit form (Figma chat-edited). The same text rules as Send. A message can't be edited to blank
       (Figma Chat / edit-blank); Delete removes it instead. A saved edit opens the chat at the message. */
    [HttpPost("Bookings/{id:int}/Messages/{messageId:int}/Edit"), ValidateAntiForgeryToken]
    public async Task<IActionResult> EditMessage(int id, int messageId, [Bind(Prefix = ChatMessageInput.Prefix)] ChatMessageInput input, string? from)
    {
        if (await _currentStudent.GetStudentId(User) is not int studentId) return await MissingStudent();
        if (!ModelState.IsValid)
            return await ChatPage(id, studentId, from, new ChatState(EditingId: messageId, EditText: input.Content, EditError: ContentError(input)));

        var result = await _messages.TryEditMessage(id, messageId, studentId, input.Content, DateTime.UtcNow);
        return result switch
        {
            ResultsFromMessage.Edited => LocalRedirect(ChatHref(id, from) + $"#message-{messageId}"),
            ResultsFromMessage.Blank or ResultsFromMessage.TooLong =>
                await ChatPage(id, studentId, from, new ChatState(EditingId: messageId, EditText: input.Content, EditError: TextError(result))),
            _ => await MessageRefused(id, studentId, from, result)
        };
    }

    // Delete in a menu opens this address: the chat with the "Delete message?" dialog over it (Figma chat-delete-confirm).
    // Nothing is deleted here. It works without JavaScript, and the browser's Back closes it.
    [HttpGet("Bookings/{id:int}/Messages/{messageId:int}/Delete")]
    public async Task<IActionResult> DeleteMessage(int id, int messageId, string? from)
    {
        if (await _currentStudent.GetStudentId(User) is not int studentId) return await MissingStudent();
        return await ChatPage(id, studentId, from, new ChatState(DeletingId: messageId));
    }

    // Delete message in the dialog (Figma chat-deleted): the chat again with the "Message deleted" toast.
    // A second press finds no message and answers 404.
    [HttpPost("Bookings/{id:int}/Messages/{messageId:int}/Delete"), ActionName(nameof(DeleteMessage)), ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteMessageConfirmed(int id, int messageId, string? from)
    {
        if (await _currentStudent.GetStudentId(User) is not int studentId) return await MissingStudent();
        var result = await _messages.TryDeleteMessage(id, messageId, studentId, DateTime.UtcNow);
        if (result != ResultsFromMessage.Deleted) return await MessageRefused(id, studentId, from, result);

        TempData["Toast"] = ChatBuilder.DeletedToast;
        return LocalRedirect(ChatHref(id, from));
    }

    /* A write the service refused for a reason other than the text. Nothing was saved.
       A hidden booking or a missing message is 404, and someone else's booking or message 403. After a check-out or
       the end, the chat opens again in its read-only state with the banner that says why (409, so an old page's
       post is not mistaken for a success). */
    private async Task<IActionResult> MessageRefused(int id, int studentId, string? from, ResultsFromMessage result)
    {
        _logger.LogWarning("[BookingsController] Chat message refused with the result {Result} for the BookingId {BookingId}", result, id);
        switch (result)
        {
            case ResultsFromMessage.BookingNotFound:
            case ResultsFromMessage.MessageNotFound:
                return NotFound();
            case ResultsFromMessage.AccessDenied:
                return StatusCode(StatusCodes.Status403Forbidden);
            case ResultsFromMessage.CheckedOut:
            case ResultsFromMessage.BookingEnded:
                Response.StatusCode = StatusCodes.Status409Conflict;
                return await ChatPage(id, studentId, from, new ChatState());
            default:
                throw new InvalidOperationException("Unexpected chat message result.");
        }
    }

    // The input model's message for the text ([Required] or MessageValidator), shown under the field.
    private string? ContentError(ChatMessageInput input) =>
        ModelState[ChatMessageInput.FieldName]?.Errors.FirstOrDefault()?.ErrorMessage ?? MessageValidator.Validate(input.Content);

    // The service's text results, as the same messages the input model shows.
    private static string TextError(ResultsFromMessage result) =>
        result == ResultsFromMessage.Blank ? MessageValidator.BlankError : MessageValidator.TooLongError;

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
                || draftReturn is not ("restore" or "selection")) return await DraftUnavailable(id);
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

        // Once the room and time are locked, the form shows the saved ones whatever the address or the draft says.
        if (await IsRoomTimeLocked(booking, DateTime.UtcNow))
        {
            var saved = ToInput(booking);
            (input.RoomId, input.Date, input.Start, input.End) = (saved.RoomId, saved.Date, saved.Start, saved.End);
            timeSent = false;
        }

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
        return await Form(input, room, banner, editing: booking);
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

        /* A locked form has no room or time fields, so the saved ones are used. A request that sends others anyway
           is answered the same way: the service refuses a room or time change after the start or a check-in. */
        if (await IsRoomTimeLocked(existing, DateTime.UtcNow))
        {
            var saved = ToInput(existing);
            (input.RoomId, input.Date, input.Start, input.End) = (saved.RoomId, saved.Date, saved.Start, saved.End);
            foreach (var field in new[] { "RoomId", "Date", "Start", "End" }) ModelState.Remove("Input." + field);
        }
        var room = await _rooms.GetById(input.RoomId);
        if (room == null) return RoomNotFound(input.RoomId);

        var banner = Validate(input, out var startUtc, out var endUtc, editing: existing);
        if (!ModelState.IsValid)
        {
            _logger.LogWarning("[BookingsController] Booking update failed validation with {ErrorCount} errors for the BookingId {BookingId} and RoomId {RoomId}",
                ModelState.ErrorCount, id, input.RoomId);
            return await Form(input, room, banner, editing: existing);
        }

        // Only what the form edits is sent. The repository keeps the organiser, the booking type and the members.
        var result = await _bookingService.TryUpdateBooking(new Booking
        {
            BookingId = id, RoomId = input.RoomId, Title = input.Title.Trim(), Description = input.Description,
            StartUtc = startUtc, EndUtc = endUtc,
            Visibility = input.Visibility, ActivityProgramme = input.ActivityProgramme, CourseCode = input.CourseCode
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
                return await Form(input, room, BookingTimeValidator.EditConflict, editing: existing);
            case ResultsFromBooking.BookingNotFound:
            case ResultsFromBooking.NotFoundRoom:
                _logger.LogWarning(refused, result, id, input.RoomId);
                return NotFound();
            case ResultsFromBooking.InvalidTimeRange:
                // As on Create: the form rules should stop this first.
                _logger.LogWarning(refused, result, id, input.RoomId);
                ModelState.AddModelError("Input.End", $"Choose an end time after {BookingTimeOptions.Value(input.Start!.Value)}.");
                return await Form(input, room, "The end time must be later than the start time.", editing: existing);
            case ResultsFromBooking.RoomOrTimeChangeRefused:
                /* The room or time could not move: the booking started or someone checked in meanwhile, the room is
                   too small for everyone holding a seat, or a member is busy then. Nobody was removed and the
                   entries stay on the form (Figma Manage / edit-refused). */
                _logger.LogWarning(refused, result, id, input.RoomId);
                return await Form(input, room,
                    "We couldn't change the room or time. Check that the room is free and fits everyone, then try again.", editing: existing);
            case ResultsFromBooking.InvalidActivity:
                // Also stopped by the form rules first. The labels are shown again with the course marked.
                _logger.LogWarning(refused, result, id, input.RoomId);
                ModelState.AddModelError("Input.CourseCode", CourseMismatch);
                return await Form(input, room, CheckFields, editing: existing);
            default:
                throw new InvalidOperationException("Unexpected booking update result.");
        }
    }

    /* A missing/expired/altered draft is visible, rather than silently dropping an unfinished booking.
       With bookingId the lost draft belonged to an edit: the page then leads back to that booking, whose saved
       values are untouched, instead of to Book a room.
       For a new booking it is Book a room with "Your selected date or time is no longer valid" (Figma
       booking-stale), with the room already chosen when roomId names one.
       A status page, so guests reach it too: RoomsController sends any visitor here when a draft is lost. */
    [HttpGet, AllowAnonymous]
    public async Task<IActionResult> DraftUnavailable(int? bookingId = null, int? roomId = null)
    {
        // Every lost-draft path ends here, also the redirects from RoomsController, so this is the one place it is logged.
        if (bookingId is int editedId)
        {
            _logger.LogWarning("[BookingsController] Booking draft unavailable for the BookingId {BookingId}", editedId);
            return View("DraftUnavailable", bookingId);
        }
        _logger.LogWarning("[BookingsController] Booking draft unavailable for a new booking");
        return await SelectionUnavailable("Choose a new date and time.",
            "Your selected date or time is no longer valid. Choose a new slot. Nothing was reserved.",
            new SelectionInput { RoomId = roomId }, draft: null);
    }

    /* Find available rooms on the page above: Book a room with the chosen room, date and time range. The fields
       only fill in the search, which checks them like any other address. A draft from Add booking details goes
       along, so Continue to booking brings the typed details back. */
    [HttpGet, AllowAnonymous]
    public IActionResult FindRooms([Bind(Prefix = "Input")] SelectionInput input, string? draft)
    {
        // An unreadable range leaves the times out, so Book a room uses its usual default time.
        var range = TimeRange(input.Time);
        return RedirectToAction("Index", "Rooms", new
        {
            roomId = input.RoomId,
            date = input.Date,
            start = range is { } r ? BookingTimeOptions.Value(r.Item1) : null,
            end = range is { } q ? BookingTimeOptions.Value(q.Item2) : null,
            draft,
            draftReturn = draft == null ? null : "selection"
        });
    }

    // Book a room with the banner and the three fields (booking-unavailable and booking-stale).
    private async Task<ViewResult> SelectionUnavailable(string lead, string banner, SelectionInput input, string? draft)
    {
        var now = CampusTimeConversion.TryToConvertToCampusTime(DateTime.UtcNow);
        var rooms = (await _rooms.GetAllRooms()).OrderBy(r => r.Name).ToList();
        if (rooms.All(r => r.RoomId != input.RoomId)) input.RoomId = null;

        var roomOptions = rooms.Select(r => new SelectListItem(r.Name, r.RoomId.ToString(CultureInfo.InvariantCulture), r.RoomId == input.RoomId)).ToList();
        var chosenDate = DateOnly.TryParseExact(input.Date, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var parsed) ? parsed : (DateOnly?)null;
        if (chosenDate == null) input.Date = null;
        var dateOptions = RoomSearchBuilder.DateOptions(chosenDate ?? DateOnly.FromDateTime(now), now);
        dateOptions.ForEach(o => o.Selected = o.Value == input.Date);

        /* The time ranges keep the length of the lost selection, two hours when it is not known, in half-hour steps
           from opening to closing. The selection itself is chosen when it is one of them. */
        var length = TimeRange(input.Time) is { } kept ? kept.Item2 - kept.Item1 : TimeSpan.FromHours(2);
        var timeOptions = BookingTimeOptions.StartTimes
            .Where(start => start.Add(length) <= BookingTimeOptions.Closing && start.Add(length) > start)
            .Select(start => (Start: start, End: start.Add(length)))
            .Select(r => new SelectListItem($"{BookingTimeOptions.Value(r.Start)}–{BookingTimeOptions.Value(r.End)}",
                $"{BookingTimeOptions.Value(r.Start)}-{BookingTimeOptions.Value(r.End)}"))
            .ToList();
        timeOptions.ForEach(o => o.Selected = o.Value == input.Time);

        ModelState.Clear();
        return View("SelectionUnavailable", new SelectionUnavailableViewModel
        {
            Lead = lead,
            Banner = new BannerModel(BannerType.Error, banner),
            Input = input,
            RoomOptions = roomOptions.Prepend(new SelectListItem("Select room", "", input.RoomId == null)).ToList(),
            DateOptions = dateOptions.Prepend(new SelectListItem("Select date", "", input.Date == null)).ToList(),
            TimeOptions = timeOptions.Prepend(new SelectListItem("Select time", "", !timeOptions.Any(o => o.Selected))).ToList(),
            Draft = draft
        });
    }

    // "14:00-16:00" as a start and an end, or null when it is not a range.
    private static (TimeOnly, TimeOnly)? TimeRange(string? time)
    {
        var parts = time?.Split('-');
        return parts is { Length: 2 }
            && TimeOnly.TryParseExact(parts[0], "HH:mm", CultureInfo.InvariantCulture, DateTimeStyles.None, out var start)
            && TimeOnly.TryParseExact(parts[1], "HH:mm", CultureInfo.InvariantCulture, DateTimeStyles.None, out var end)
            && end > start ? (start, end) : null;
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

    // The room and time can't change once the booking has started or anyone has checked in (spec 04, D08).
    // The service checks this again inside its save transaction.
    private async Task<bool> IsRoomTimeLocked(Booking booking, DateTime nowUtc) =>
        booking.StartUtc <= nowUtc || (await _attendanceRecords.GetAttendanceForBooking(booking.BookingId)).Any();

    // A saved booking as form input, with its UTC times as a campus date, start and end.
    private static BookingFormInput ToInput(Booking booking)
    {
        var start = CampusTimeConversion.TryToConvertToCampusTime(booking.StartUtc);
        var end = CampusTimeConversion.TryToConvertToCampusTime(booking.EndUtc);
        return new BookingFormInput
        {
            RoomId = booking.RoomId, Title = booking.Title, Description = booking.Description,
            Date = DateOnly.FromDateTime(start), Start = TimeOnly.FromDateTime(start), End = TimeOnly.FromDateTime(end),
            Visibility = booking.Visibility, ActivityProgramme = booking.ActivityProgramme, CourseCode = booking.CourseCode
        };
    }

    // Form messages for the activity labels and Invite students. The invite wording is the design's (Book / invite-error).
    private const string CheckFields = "Check the highlighted fields.";
    private const string CourseMismatch = "Choose a course from the selected programme.";
    private const string OrganiserBusyMessage = "You're already in another booking at this time. Choose another time.";

    private static string InviteeMessage(InviteeProblem problem) => problem switch
    {
        InviteeProblem.Repeated => "You've already added this student.",
        InviteeProblem.Organiser => "You're already in this booking.",
        _ => "No student uses this email."
    };

    // The organiser takes one seat, so the room's capacity is the whole group.
    private static string SeatsMessage(int capacity) => $"Only {capacity} people fit in this room.";

    /* Who can join and the labels. The radio buttons and dropdowns only offer valid values, so these messages
       follow a changed request, or a course left over from another programme when JavaScript is off. */
    private void ValidateActivity(BookingFormInput input)
    {
        if (ModelState["Input.Visibility"]?.Errors.Count > 0 || !Enum.IsDefined(input.Visibility))
        {
            ModelState.Remove("Input.Visibility");
            ModelState.AddModelError("Input.Visibility", "Choose who can join.");
        }
        if (input.ActivityProgramme != null && !ActivityOptions.Programmes.Contains(input.ActivityProgramme))
            ModelState.AddModelError("Input.ActivityProgramme", "Choose a programme from the list.");
        else if (!ActivityOptions.IsValid(input.ActivityProgramme, input.CourseCode))
            ModelState.AddModelError("Input.CourseCode", CourseMismatch);
    }

    /* The invited students for Review and for a refused Confirm. An email still typed in the search field counts
       as added, so pressing Review booking never drops it. Each problem goes beside its student, or under the field
       for the typed email. A typed email with no problem joins the list and the field is emptied. */
    private async Task CheckInviteesOnForm(BookingFormInput input, int organiserStudentId, Room room)
    {
        var typed = input.InviteeEmail?.Trim();
        var emails = input.Invitees.ToList();
        var typedIndex = string.IsNullOrEmpty(typed) ? -1 : emails.Count;
        if (typedIndex >= 0) emails.Add(typed!);
        if (emails.Count == 0) return;

        var problems = await _bookingService.CheckInvitees(organiserStudentId, emails);
        foreach (var (index, problem) in problems)
        {
            ModelState.AddModelError(index == typedIndex ? "Input.InviteeEmail" : $"Input.Invitees[{index}]", InviteeMessage(problem));
        }
        if (problems.Count == 0 && 1 + emails.Count > room.Capacity)
        {
            ModelState.AddModelError("Input.InviteeEmail", SeatsMessage(room.Capacity));
        }
        else if (typedIndex >= 0 && !problems.ContainsKey(typedIndex))
        {
            input.Invitees = emails;
            input.InviteeEmail = null;
            ShowValue("InviteeEmail", "");
        }
    }

    // The student's name for the screen-reader status after Add or Remove, or the email when no student uses it.
    private async Task<string> StudentLabel(string email) => (await _students.FindStudentByEmail(email))?.Name ?? email;

    // Each email with the name on its student profile, or no name when no student uses it any more.
    private async Task<List<(string Email, string? Name)>> InviteeNames(IEnumerable<string> emails)
    {
        var names = new List<(string, string?)>();
        foreach (var email in emails)
        {
            names.Add((email, (await _students.FindStudentByEmail(email))?.Name));
        }
        return names;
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
        ValidateActivity(input);

        // The combined title banners only apply when the title is the one problem outside the times.
        var missingTitle = string.IsNullOrWhiteSpace(input.Title);
        var otherErrors = new[] { "Input.Description", "Input.Visibility", "Input.ActivityProgramme", "Input.CourseCode" }
            .Any(key => ModelState[key]?.Errors.Count > 0);
        var textErrors = otherErrors || ModelState["Input.Title"]?.Errors.Count > 0;
        if (missingTitle && errors.Count == 0 && !otherErrors)
            return "Enter a booking title.";
        if (missingTitle && errors.Count > 0 && errors.All(e => e.Rule == BookingTimeRule.Missing) && !otherErrors)
            return "Enter a title and select a date, start time and end time.";
        // Edit booking only (spec 03, Copy and validation): a missing title together with an end that is not after the start.
        if (editing != null && missingTitle && errors.Count > 0 && errors.All(e => e.Rule == BookingTimeRule.EndNotAfterStart)
            && !otherErrors)
            return "Enter a booking title and choose an end time after the start time.";
        if (textErrors) return CheckFields;
        return BookingTimeValidator.Banner(errors) ?? (ModelState.IsValid ? null : CheckFields);
    }

    // Reuse the existing dropdown helpers. Invalid selections never get silently replaced by a bookable default.
    // Add booking details and Edit booking are built here from the same model; editing is the saved booking
    // on Edit, which picks the Edit view and keeps My bookings as the active nav item.
    // timeRefused opens the date and time for valid times that were refused (the organiser is busy then).
    private async Task<ViewResult> Form(BookingFormInput input, Room room, string? banner = null, Booking? editing = null,
        bool timeRefused = false)
    {
        // Add booking details lists the invited students by name, with any message from the last check beside them.
        var invitees = new List<InviteeRowModel>();
        if (editing == null)
        {
            var names = await InviteeNames(input.Invitees);
            for (var i = 0; i < names.Count; i++)
            {
                invitees.Add(new InviteeRowModel(i, names[i].Email, names[i].Name,
                    ModelState[$"Input.Invitees[{i}]"]?.Errors.FirstOrDefault()?.ErrorMessage));
            }
        }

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
            RoomTimeLocked = editing != null && await IsRoomTimeLocked(editing, DateTime.UtcNow),
            BookingId = editing?.BookingId,
            Room = new RoomSummaryModel(room.Name, room.Capacity, EquipmentOptions.All.Where(room.Equipment.Contains).ToList(), room.Campus, room.Building, room.Floor),
            Banner = banner == null ? null : new BannerModel(BannerType.Error, banner),
            TimeRefused = timeRefused,
            EditTime = timeRefused || input.Date == null || !validStart || !validEnd || new[] { "Date", "Start", "End" }.Any(f => ModelState["Input." + f]?.Errors.Count > 0),
            DateText = input.Date is DateOnly d ? BookingDisplay.DateText(d.ToDateTime(TimeOnly.MinValue)) : "",
            TimeText = input.Start is TimeOnly a && input.End is TimeOnly b ? BookingTimeOptions.Value(a) + "–" + BookingTimeOptions.Value(b) : "",
            DateOptions = input.Date is DateOnly chosen ? RoomSearchBuilder.DateOptions(chosen, now)
                : RoomSearchBuilder.WithBlank(RoomSearchBuilder.DateOptions(DateOnly.FromDateTime(now), now)),
            StartOptions = RoomSearchBuilder.TimeOptions(BookingTimeOptions.StartTimes, input.Start),
            EndOptions = RoomSearchBuilder.TimeOptions(BookingTimeOptions.EndTimes, input.End),
            ProgrammeOptions = ProgrammeOptions,
            CourseOptions = CourseOptions(),
            Invitees = invitees
        });
    }

    // The programme names as stored, after an empty first choice. The dropdown helper selects the current value.
    private static readonly IReadOnlyList<SelectListItem> ProgrammeOptions =
        ActivityOptions.Programmes.Select(p => new SelectListItem(p, p)).Prepend(new SelectListItem("Select programme", "")).ToList();

    /* Every course, grouped under its programme, after an empty first choice. The group label is the programme name,
       which booking-form.js matches against the Programme field. A new list each time, because the dropdown helper
       marks the selected item on the list it is given. */
    private static List<SelectListItem> CourseOptions()
    {
        var groups = ActivityOptions.Programmes.ToDictionary(p => p, p => new SelectListGroup { Name = p });
        return ActivityOptions.Courses
            .Select(c => new SelectListItem(BookingDisplay.CourseText(c.Code), c.Code) { Group = groups[c.Programme] })
            .Prepend(new SelectListItem("Select course", ""))
            .ToList();
    }

    // Capture attempted text before model-binding normalisation; protected snapshots are only navigation data.
    private string Attempted(string field) => ModelState["Input." + field]?.AttemptedValue ?? "";
    private BookingDraft Capture(BookingFormInput input, string purpose, int? bookingId = null) => new(purpose,
        Attempted("Title"), Attempted("Description"), input.RoomId.ToString(CultureInfo.InvariantCulture),
        ModelState["Input.Date"]?.AttemptedValue ?? (input.Date is DateOnly d ? BookingTimeOptions.Value(d) : ""),
        ModelState["Input.Start"]?.AttemptedValue ?? (input.Start is TimeOnly s ? BookingTimeOptions.Value(s) : ""),
        ModelState["Input.End"]?.AttemptedValue ?? (input.End is TimeOnly e ? BookingTimeOptions.Value(e) : ""),
        bookingId?.ToString(CultureInfo.InvariantCulture),
        ModelState["Input.Visibility"]?.AttemptedValue ?? input.Visibility.ToString(),
        input.ActivityProgramme ?? "", input.CourseCode ?? "", input.Invitees.ToList(),
        ModelState["Input.InviteeEmail"]?.AttemptedValue ?? input.InviteeEmail ?? "");
    private void ShowValue(string field, string value) => ModelState.SetModelValue("Input." + field, value, value);

    // My bookings on the tab that lists this booking: Past once it has ended, otherwise Upcoming (plain /Bookings).
    // The split is the repository's own: a booking in progress still counts as upcoming.
    private string ListHrefFor(Booking booking) => ListHref(new BookingListState(
        ParticipationRules.EffectiveEndUtc(booking) <= DateTime.UtcNow ? BookingListTab.Past : BookingListTab.Upcoming, Search: null));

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
