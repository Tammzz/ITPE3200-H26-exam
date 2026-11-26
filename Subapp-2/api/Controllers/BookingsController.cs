using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using RoomBooking.DAL;
using RoomBooking.DTOs;
using RoomBooking.Helpers;
using RoomBooking.Models;
using RoomBooking.Service;

namespace RoomBooking.Controllers;

/* Bookings (spec 03, the API contract's Bookings section): My bookings, the booking page, Review and Confirm booking,
   Edit booking and Cancel booking, plus joining and the Members tab (spec 04) and the organiser's side of invitations
   (spec 06): the invitee check, the student suggestions and Invite students. Their addresses start with /api/bookings.
   BookingService, ParticipationService and BookingAccessService do the work with Subapp 1's rules, and
   BookingFormValidator holds its form rules. Check-in, check-out and End booking on the attendance card (spec 07, the
   API contract's Attendance and ending section) go through AttendanceService. The student always comes from the token. */
[ApiController]
[Route("api/bookings")]
[Authorize]
public class BookingsController : ApiControllerBase
{
    private readonly IBookingRepository _bookings;
    private readonly IBookingService _bookingService;
    private readonly IRoomRepository _rooms;
    private readonly IBookingAccessService _access;
    private readonly IAttendanceService _attendance; // Check-in, check-out and End booking. A due release is saved first, so an ended booking is on the right tab.
    private readonly IAttendanceRepository _attendanceRecords; // Whether anyone has checked in, which locks the room and time, and the attendance card.
    private readonly IParticipationService _participation; // Joining, rejoining, inviting and the student suggestions.
    private readonly IParticipantRepository _participants; // The Members tab's rows, and the student's own row for the attendance card.
    private readonly IStudentRepository _students; // The invitees' names on the booking form.
    private readonly ICurrentStudentService _currentStudent;
    private readonly ILogger<BookingsController> _logger;

    public BookingsController(IBookingRepository bookings, IBookingService bookingService, IRoomRepository rooms,
        IBookingAccessService access, IAttendanceService attendance, IAttendanceRepository attendanceRecords,
        IParticipationService participation, IParticipantRepository participants, IStudentRepository students,
        ICurrentStudentService currentStudent, ILogger<BookingsController> logger)
    {
        _bookings = bookings;
        _bookingService = bookingService;
        _rooms = rooms;
        _access = access;
        _attendance = attendance;
        _attendanceRecords = attendanceRecords;
        _participation = participation;
        _participants = participants;
        _students = students;
        _currentStudent = currentStudent;
        _logger = logger;
    }

    /* My bookings: the bookings the student organises or is or was a member of. Upcoming lists those that haven't
       ended, including one in progress, soonest first. Past lists the ended ones, most recent first. The search matches
       the title, the room name or the course code. Invitations have their own list. */
    [HttpGet]
    public async Task<ActionResult<BookingListResponse>> GetBookings([FromQuery] MyBookingsQuery query)
    {
        // The token check makes sure the student exists. Null only if the profile is deleted during this request.
        if (await _currentStudent.GetStudentId(User) is not int studentId)
            return Unauthorized();

        var nowUtc = DateTime.UtcNow;
        await _attendance.ProcessDueRelease(nowUtc);
        var bookings = await _bookings.GetBookings(new BookingListQuery
        {
            StudentId = studentId,
            Tab = query.Tab,
            Search = query.Search,
            NowUtc = nowUtc
        });
        return new BookingListResponse { Bookings = bookings.Select(ToListItem).ToList() };
    }

    /* The booking page with the student's attendance card: the organiser and members may open it, and anyone else
       gets the contract's 404 or 403. A due release is saved first, so the card shows a missed deadline. */
    [HttpGet("{id:int}")]
    public async Task<ActionResult<BookingResponse>> GetBooking(int id)
    {
        if (await _currentStudent.GetStudentId(User) is not int studentId)
            return Unauthorized();

        var nowUtc = DateTime.UtcNow;
        await _attendance.ProcessDueRelease(nowUtc);
        var (access, booking) = await _access.GetAccess(id, studentId, nowUtc);
        if (access is BookingAccess.Hidden or BookingAccess.Denied || booking == null)
            return BookingRefused(id, access);
        return await ToResponse(booking, access == BookingAccess.Organiser, studentId, nowUtc);
    }

    /* Review booking: Subapp 1's form rules, the invitees and whether the organiser is busy then, without saving. As on
       Subapp 1's Review, the room is neither checked nor held, so a clash shows when saving. */
    [HttpPost("check")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> CheckBooking(NewBookingRequest request)
    {
        if (await _currentStudent.GetStudentId(User) is not int studentId)
            return Unauthorized();
        var room = await _rooms.GetById(request.RoomId);
        if (room == null)
            return RoomNotFound(request.RoomId);

        var nowUtc = DateTime.UtcNow;
        var errors = BookingFormValidator.Validate(request, CampusTimeConversion.TryToConvertToCampusTime(nowUtc),
            out var startUtc, out var endUtc);
        var invitees = request.Invitees ?? [];
        var inviteeErrors = BookingFormValidator.InviteeErrors(
            await _bookingService.CheckInvitees(studentId, invitees), invitees.Count, room.Capacity);
        if (errors.Count > 0 || inviteeErrors.Count > 0)
        {
            // Any other field's problem makes it InvalidFields. Invitee problems alone keep their own result.
            var result = errors.Count > 0 ? (ResultsFromBooking?)null
                : inviteeErrors.ContainsKey("Invitees") ? ResultsFromBooking.TooManyInvitees : ResultsFromBooking.InvalidInvitees;
            foreach (var (field, message) in inviteeErrors)
                errors[field] = message;
            // The count only: the messages and the typed values stay out of the log, as in Subapp 1.
            _logger.LogWarning("[BookingsController] Booking review failed validation with {ErrorCount} errors for the RoomId {RoomId}",
                errors.Count, request.RoomId);
            return result is ResultsFromBooking inviteeResult ? FieldErrors(inviteeResult, errors) : FieldErrors(errors);
        }

        // Only once everything else is right, as in Subapp 1. Saving asks the same question again.
        if (await _bookingService.IsOrganiserBusy(studentId, startUtc, endUtc, nowUtc))
        {
            _logger.LogWarning("[BookingsController] Booking review refused because the organiser is busy then, for the RoomId {RoomId}",
                request.RoomId);
            return Refused(ResultsFromBooking.OrganiserBusy);
        }
        return NoContent();
    }

    /* Confirm booking: the same form rules, then BookingService.TryCreateBooking. It checks the room, the organiser and
       the invitees again inside one transaction, and saves the booking with the organiser's membership and the
       invitations, or nothing. The organiser is the signed-in student. */
    [HttpPost]
    [ProducesResponseType<BookingCreatedResponse>(StatusCodes.Status201Created)]
    public async Task<IActionResult> CreateBooking(NewBookingRequest request)
    {
        if (await _currentStudent.GetStudentId(User) is not int studentId)
            return Unauthorized();
        var room = await _rooms.GetById(request.RoomId);
        if (room == null)
            return RoomNotFound(request.RoomId);

        var nowUtc = DateTime.UtcNow;
        var errors = BookingFormValidator.Validate(request, CampusTimeConversion.TryToConvertToCampusTime(nowUtc),
            out var startUtc, out var endUtc);
        if (errors.Count > 0)
        {
            _logger.LogWarning("[BookingsController] Booking creation failed validation with {ErrorCount} errors for the RoomId {RoomId}",
                errors.Count, request.RoomId);
            return FieldErrors(errors);
        }

        var booking = new Booking
        {
            RoomId = request.RoomId,
            Title = request.Title!.Trim(), // Saved without spaces around it, as in Subapp 1
            Description = string.IsNullOrWhiteSpace(request.Description) ? null : request.Description, // Empty or only spaces is saved as none, as in Subapp 1
            StartUtc = startUtc,
            EndUtc = endUtc,
            Type = BookingType.StudentBooking,
            Visibility = request.Visibility!.Value,
            ActivityProgramme = request.ActivityProgramme,
            CourseCode = request.CourseCode,
            OrganiserStudentId = studentId // From the token, never the request. TryCreateBooking also saves their Joined row
        };
        var invitees = request.Invitees ?? [];
        var result = await _bookingService.TryCreateBooking(booking, nowUtc, invitees);
        if (result == ResultsFromBooking.Success)
            return Created($"/api/bookings/{booking.BookingId}", new BookingCreatedResponse { BookingId = booking.BookingId });

        // A refused save logs one line with the result's name. Nothing was saved.
        _logger.LogWarning("[BookingsController] Booking creation failed with the result {Result} for the RoomId {RoomId}",
            result, request.RoomId);
        return result switch
        {
            // An email stopped being usable, or seats ran out, after Review: the messages come back beside the students.
            ResultsFromBooking.InvalidInvitees or ResultsFromBooking.TooManyInvitees =>
                await InviteeRefusal(studentId, invitees, room.Capacity, result),
            // The form rules stop these first, so they only follow a gap between the form and the service, as in Subapp 1.
            ResultsFromBooking.InvalidTimeRange => FieldErrors(result, new Dictionary<string, string>
                { ["End"] = $"Choose an end time after {BookingTimeOptions.Value(request.Start!.Value)}." }),
            ResultsFromBooking.InvalidActivity => FieldErrors(result, new Dictionary<string, string>
                { ["CourseCode"] = BookingFormValidator.CourseMismatch }),
            ResultsFromBooking.NotFoundRoom => RoomNotFound(request.RoomId),
            _ => Refused(result) // Clash and OrganiserBusy: 409
        };
    }

    /* Edit booking: only the organiser, until the booking ends, as Subapp 1 offers Edit booking only then. The form
       rules are Subapp 1's, with its one exception: a date or start the booking already had may have passed. Then
       BookingService.TryUpdateBooking checks the room and clashes in one transaction. Once the booking has started or
       anyone has checked in, it refuses a new room or time, and also when someone holding a seat wouldn't fit or is
       busy then. While they are locked, the client sends the saved room and times, so a different one is refused.
       The answer is the saved booking, as from GET. */
    [HttpPut("{id:int}")]
    public async Task<ActionResult<BookingResponse>> UpdateBooking(int id, BookingDetailsRequest request)
    {
        if (await _currentStudent.GetStudentId(User) is not int studentId)
            return Unauthorized();

        var nowUtc = DateTime.UtcNow;
        await _attendance.ProcessDueRelease(nowUtc); // First, so a booking released just now counts as closed
        var (access, existing) = await _access.GetAccess(id, studentId, nowUtc);
        if (access != BookingAccess.Organiser || existing == null)
            return BookingRefused(id, access); // 404 when the booking is hidden from the student, otherwise 403
        if (!ParticipationRules.IsOpen(existing, nowUtc))
        {
            // Ended or released, so canEdit is false. The same result the joining and attendance endpoints give then.
            _logger.LogWarning("[BookingsController] Booking update refused because the booking has ended, for the BookingId {BookingId}", id);
            return Refused(ResultsFromParticipation.BookingClosed);
        }
        if (await _rooms.GetById(request.RoomId) == null)
            return RoomNotFound(request.RoomId);

        var errors = BookingFormValidator.Validate(request, CampusTimeConversion.TryToConvertToCampusTime(nowUtc),
            out var startUtc, out var endUtc, editing: existing);
        if (errors.Count > 0)
        {
            _logger.LogWarning("[BookingsController] Booking update failed validation with {ErrorCount} errors for the BookingId {BookingId} and RoomId {RoomId}",
                errors.Count, id, request.RoomId);
            return FieldErrors(errors);
        }

        // Only what the form edits. The repository keeps the organiser, the type and the members.
        var result = await _bookingService.TryUpdateBooking(new Booking
        {
            BookingId = id,
            RoomId = request.RoomId,
            Title = request.Title!.Trim(),
            Description = string.IsNullOrWhiteSpace(request.Description) ? null : request.Description,
            StartUtc = startUtc,
            EndUtc = endUtc,
            Visibility = request.Visibility!.Value,
            ActivityProgramme = request.ActivityProgramme,
            CourseCode = request.CourseCode
        }, nowUtc);
        if (result == ResultsFromBooking.Success)
        {
            // Read again, so the answer has the saved values and, after a room change, the new room.
            var saved = await _bookings.FindBookingWithOrganiser(id);
            if (saved != null)
                return await ToResponse(saved, isOrganiser: true, studentId, nowUtc);
            return Refused(ResultsFromBooking.BookingNotFound); // Cancelled in another tab just after the save
        }

        // A refused save logs one line with the result's name. Nothing was saved.
        _logger.LogWarning("[BookingsController] Booking update failed with the result {Result} for the BookingId {BookingId} and RoomId {RoomId}",
            result, id, request.RoomId);
        return result switch
        {
            // As on Confirm booking, the form rules stop these first.
            ResultsFromBooking.InvalidTimeRange => FieldErrors(result, new Dictionary<string, string>
                { ["End"] = $"Choose an end time after {BookingTimeOptions.Value(request.Start!.Value)}." }),
            ResultsFromBooking.InvalidActivity => FieldErrors(result, new Dictionary<string, string>
                { ["CourseCode"] = BookingFormValidator.CourseMismatch }),
            _ => Refused(result) // Clash and RoomOrTimeChangeRefused: 409. BookingNotFound and NotFoundRoom: 404
        };
    }

    /* Cancel booking: only the organiser, and only before the start. The booking is deleted with its chat, members,
       invitations and attendance records. The access rule answers first, as in Subapp 1: on its own, the service
       refuses anyone but the organiser with AccessDenied, which would tell a stranger that a Private booking exists.
       BookingService.TryCancelBooking then checks the organiser and the start again inside its transaction, so a
       booking that started, changed organiser or was cancelled after the client loaded it is refused. */
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> CancelBooking(int id)
    {
        if (await _currentStudent.GetStudentId(User) is not int studentId)
            return Unauthorized();

        var nowUtc = DateTime.UtcNow;
        var (access, _) = await _access.GetAccess(id, studentId, nowUtc);
        if (access != BookingAccess.Organiser)
            return BookingRefused(id, access); // 404 when the booking is hidden from the student, otherwise 403

        var result = await _bookingService.TryCancelBooking(id, studentId, nowUtc);
        if (result == ResultsFromCancellation.Cancelled)
            return NoContent();

        // A refused cancellation logs one line with the result's name, as in Subapp 1. Nothing was deleted.
        _logger.LogWarning("[BookingsController] Booking cancellation failed with the result {Result} for the BookingId {BookingId}",
            result, id);
        return Refused(result); // AlreadyStarted: 409. BookingNotFound: 404. AccessDenied: 403
    }

    /* Join activity on the activity preview, and Rejoin on the attendance card. In one transaction, TryJoinBooking saves
       a due release and refuses a booking that has ended, even to its members. Then it checks the student's own place,
       their other bookings at that time and the seats, so two students can't both take the last seat. Joined, Rejoined
       and AlreadyMember answer 200, because Subapp 1 opens the booking page for all three. A repeated join changes
       nothing. */
    [HttpPost("{id:int}/join")]
    public async Task<ActionResult<ParticipationResponse>> JoinBooking(int id)
    {
        if (await _currentStudent.GetStudentId(User) is not int studentId)
            return Unauthorized();

        var result = await _participation.TryJoinBooking(id, studentId, DateTime.UtcNow);
        if (result is ResultsFromParticipation.Joined or ResultsFromParticipation.Rejoined or ResultsFromParticipation.AlreadyMember)
            return new ParticipationResponse { Result = result };

        // A refused join logs one line with the result's name, as in Subapp 1.
        _logger.LogWarning("[BookingsController] Join refused with the result {Result} for the BookingId {BookingId}", result, id);
        return Refused(result); // AlreadyInvited, Full, Conflict and BookingClosed: 409. BookingNotFound: 404
    }

    /* Check in from the attendance card. The organiser or a member, a former member included: 404 when the booking is
       hidden from the student, 403 for anyone else, as in Subapp 1. TryCheckIn checks the membership, the time, the
       room and the ending again in one transaction. Success and AlreadyCheckedIn answer 200, because a second press
       changes nothing. */
    [HttpPost("{id:int}/check-in")]
    public async Task<ActionResult<CheckInResponse>> CheckIn(int id)
    {
        if (await _currentStudent.GetStudentId(User) is not int studentId)
            return Unauthorized();

        var nowUtc = DateTime.UtcNow;
        var (access, _) = await _access.GetAccess(id, studentId, nowUtc);
        if (access is BookingAccess.Hidden or BookingAccess.Denied)
            return BookingRefused(id, access);

        var result = await _attendance.TryCheckIn(id, studentId, nowUtc);
        if (result is AttendanceCheckResult.Success or AttendanceCheckResult.AlreadyCheckedIn)
            return new CheckInResponse { Result = result };
        if (result == AttendanceCheckResult.BookingNotFound)
            return BookingRefused(id, BookingAccess.Hidden); // Cancelled just after the access check

        // A refused check-in logs one line with the result's name, as in Subapp 1. Nothing was saved.
        _logger.LogWarning("[BookingsController] Check-in refused with the result {Result} for the BookingId {BookingId}", result, id);
        return Refused(result); // RoomOccupied, TooEarly, BookingClosed and NotMember: 409
    }

    /* Check out in the dialog. attendanceId is the card's openAttendanceId, so an old page can't close a later
       check-in. In the same transaction, TryCheckOut ends the booking when fewer than 2 members stay checked in, or
       hands it over to the member still checked in who joined first when the organiser leaves. newOrganiserName
       names them, for the checked-out card's "… is now the organiser." */
    [HttpPost("{id:int}/check-out")]
    public async Task<ActionResult<CheckOutResponse>> CheckOut(int id, CheckOutRequest request)
    {
        if (await _currentStudent.GetStudentId(User) is not int studentId)
            return Unauthorized();

        var nowUtc = DateTime.UtcNow;
        var (access, _) = await _access.GetAccess(id, studentId, nowUtc);
        if (access is BookingAccess.Hidden or BookingAccess.Denied)
            return BookingRefused(id, access);

        var result = await _attendance.TryCheckOut(id, studentId, request.AttendanceId!.Value, nowUtc);
        if (result == AttendanceCheckResult.Success)
        {
            // After the organiser's check-out, a different organiser means the booking was handed over. Named once, as in Subapp 1.
            string? newOrganiserName = null;
            if (access == BookingAccess.Organiser
                && (await _bookings.FindBookingWithOrganiser(id))?.OrganiserStudent is { } organiser
                && organiser.StudentId != studentId)
                newOrganiserName = organiser.Name;
            return new CheckOutResponse { Result = result, NewOrganiserName = newOrganiserName };
        }
        if (result == AttendanceCheckResult.BookingNotFound)
            return BookingRefused(id, BookingAccess.Hidden);

        // A second press or an old page (NoOpenAttendance, NotMember), or a booking that ended meanwhile (BookingClosed).
        _logger.LogWarning("[BookingsController] Check-out refused with the result {Result} for the BookingId {BookingId}", result, id);
        return Refused(result); // 409
    }

    /* End booking in the dialog: only the organiser, as in Subapp 1, so 404 when the booking is hidden from the
       student and 403 otherwise. TryEndBooking checks the organiser, the start and the ending again in one
       transaction, then closes every open attendance record and removes pending invitations. */
    [HttpPost("{id:int}/end")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> EndBooking(int id)
    {
        if (await _currentStudent.GetStudentId(User) is not int studentId)
            return Unauthorized();

        var nowUtc = DateTime.UtcNow;
        var (access, _) = await _access.GetAccess(id, studentId, nowUtc);
        if (access != BookingAccess.Organiser)
            return BookingRefused(id, access);

        var result = await _attendance.TryEndBooking(id, studentId, nowUtc);
        if (result == AttendanceEndResult.Ended)
            return NoContent();
        if (result == AttendanceEndResult.BookingNotFound)
            return BookingRefused(id, BookingAccess.Hidden);

        // A refused end logs one line with the result's name, as in Subapp 1. AccessDenied means the organiser handed
        // the booking over after the check above.
        _logger.LogWarning("[BookingsController] End booking refused with the result {Result} for the BookingId {BookingId}", result, id);
        return Refused(result); // AlreadyEnded, BookingClosed and NotStarted: 409. AccessDenied: 403
    }

    /* The booking page's Members tab, as in Subapp 1: the seats reserved, the joined members with the organiser first,
       and the invitations that still hold a seat. Checked-out members, expired invitations and deleted accounts aren't
       listed. Access is the Overview's, and a due release is saved first, as there, so a booking released just now
       offers no Invite students. */
    [HttpGet("{id:int}/members")]
    public async Task<ActionResult<BookingMembersResponse>> GetMembers(int id)
    {
        if (await _currentStudent.GetStudentId(User) is not int studentId)
            return Unauthorized();

        var nowUtc = DateTime.UtcNow;
        await _attendance.ProcessDueRelease(nowUtc);
        var (access, booking) = await _access.GetAccess(id, studentId, nowUtc);
        if (access is BookingAccess.Hidden or BookingAccess.Denied || booking == null)
            return BookingRefused(id, access);
        return await ToMembers(booking, access, studentId, nowUtc);
    }

    /* Add under Invite students on the booking form. invitees is the list so far with the typed email last. Spaces
       around each email are removed, as Subapp 1's Add removes them from the typed one. The rules are Review booking's:
       a message beside each student who can't be invited, then the seats once nobody is refused. Nothing is saved or
       logged, and the answer gives the names for the list and Review booking. */
    [HttpPost("invitees/check")]
    public async Task<ActionResult<InviteeCheckResponse>> CheckInvitees(InviteeCheckRequest request)
    {
        if (await _currentStudent.GetStudentId(User) is not int studentId)
            return Unauthorized();
        var room = await _rooms.GetById(request.RoomId);
        if (room == null)
            return RoomNotFound(request.RoomId);

        var invitees = (request.Invitees ?? []).Select(email => email?.Trim() ?? "").ToList();
        var errors = BookingFormValidator.InviteeErrors(
            await _bookingService.CheckInvitees(studentId, invitees), invitees.Count, room.Capacity);
        if (errors.Count > 0)
            return FieldErrors(errors.ContainsKey("Invitees") ? ResultsFromBooking.TooManyInvitees : ResultsFromBooking.InvalidInvitees, errors);

        // The names for the list. An account deleted since the check above is refused like any unknown email.
        var checkedInvitees = new List<CheckedInvitee>();
        for (var i = 0; i < invitees.Count; i++)
        {
            if (await _students.FindStudentByEmail(invitees[i]) is not Student student)
                return FieldErrors(ResultsFromBooking.InvalidInvitees, BookingFormValidator.InviteeErrors(
                    new Dictionary<int, InviteeProblem> { [i] = InviteeProblem.NotRegistered }, invitees.Count, room.Capacity));
            checkedInvitees.Add(new CheckedInvitee { Email = invitees[i], Name = student.Name });
        }
        return new InviteeCheckResponse { Invitees = checkedInvitees };
    }

    /* Invite students on the Members tab. Only the organiser: 404 when the booking is hidden from the student, 403
       otherwise. The email is checked next, with Subapp 1's messages. Then, in one transaction, TryInviteStudent saves a
       due release, refuses an ended booking, finds the student, removes invitations that have run out and checks the
       student's place and the seats, so two invitations can't both take the last seat. The answer is the Members tab
       with the new invitation, as from GET. The email is never logged. */
    [HttpPost("{id:int}/invitations")]
    [ProducesResponseType<BookingMembersResponse>(StatusCodes.Status201Created)]
    public async Task<IActionResult> InviteStudent(int id, InvitationRequest request)
    {
        if (await _currentStudent.GetStudentId(User) is not int studentId)
            return Unauthorized();
        var (access, _) = await _access.GetAccess(id, studentId, DateTime.UtcNow);
        if (access != BookingAccess.Organiser)
            return BookingRefused(id, access);

        var email = request.Email?.Trim() ?? "";
        if (email.Length == 0)
            return FieldErrors(new Dictionary<string, string> { ["Email"] = "Enter the student’s email address." });
        if (AccountFields.EmailFormatError(email) is string formatError)
            return FieldErrors(new Dictionary<string, string> { ["Email"] = formatError });

        var nowUtc = DateTime.UtcNow;
        var result = await _participation.TryInviteStudent(id, studentId, email, nowUtc);
        if (result == ResultsFromParticipation.Invited)
        {
            // Read again, so the tab has the new invitation. A booking cancelled just after is 404.
            var (accessNow, booking) = await _access.GetAccess(id, studentId, nowUtc);
            if (accessNow != BookingAccess.Organiser || booking == null)
                return BookingRefused(id, accessNow);
            return Created($"/api/bookings/{id}/members", await ToMembers(booking, accessNow, studentId, nowUtc));
        }
        // The service checks the organiser again inside its transaction, so these follow a change after the check above.
        if (result == ResultsFromParticipation.BookingNotFound)
            return BookingRefused(id, BookingAccess.Hidden);
        if (result == ResultsFromParticipation.AccessDenied)
            return BookingRefused(id, BookingAccess.Denied);

        // A refused invitation logs one line with the result's name, as in Subapp 1. Nothing was saved.
        _logger.LogWarning("[BookingsController] Invitation refused with the result {Result} for the BookingId {BookingId}", result, id);
        return result == ResultsFromParticipation.StudentNotFound
            ? FieldErrors(result, new Dictionary<string, string> { ["Email"] = "No student uses this email." })
            : Refused(result); // AlreadyMember, AlreadyInvited, Full and BookingClosed: 409
    }

    /* The student suggestions under Invite students, on the booking form and the Members tab: at most 5 students whose
       email starts with the typed text, sorted by email. The booking form sends the emails already on its list as
       added. The Members tab sends its booking, which must be the student's own: 404 when it's hidden from them, 403
       otherwise, as for Invite students. 30 a minute per account, then 429. Choosing a student only fills in the email,
       so Add and Invite still check them. Only the number found is logged, as in Subapp 1. */
    [HttpGet("invitees/suggestions")]
    [EnableRateLimiting(InviteSuggestionLimits.Policy)]
    public async Task<ActionResult<InviteeSuggestionsResponse>> GetInviteeSuggestions([FromQuery] InviteeSuggestionsQuery query)
    {
        if (await _currentStudent.GetStudentId(User) is not int studentId)
            return Unauthorized();
        if (query.BookingId is int id)
        {
            var (access, _) = await _access.GetAccess(id, studentId, DateTime.UtcNow);
            if (access != BookingAccess.Organiser)
                return BookingRefused(id, access);
        }

        var students = await _participation.SuggestInvitees(studentId, query.BookingId, query.Q, query.Added ?? [], DateTime.UtcNow);
        _logger.LogInformation("[BookingsController] Invite suggestions found {Count} students", students.Count);
        return new InviteeSuggestionsResponse
        {
            Students = students.Select(s => new SuggestedStudent { Name = s.Name, Email = s.Email }).ToList()
        };
    }

    // Confirm booking found the invitees refused: the same messages as Review. If they've cleared up meanwhile, it was
    // the seats, as in Subapp 1.
    private async Task<ObjectResult> InviteeRefusal(int organiserId, List<string> invitees, int capacity, ResultsFromBooking result)
    {
        var errors = BookingFormValidator.InviteeErrors(
            await _bookingService.CheckInvitees(organiserId, invitees), invitees.Count, capacity);
        if (errors.Count == 0)
            errors["Invitees"] = BookingFormValidator.SeatsMessage(capacity);
        return FieldErrors(result, errors);
    }

    // An unknown room: 404 NotFoundRoom, logged as in Subapp 1.
    private ObjectResult RoomNotFound(int id)
    {
        _logger.LogWarning("[BookingsController] Room not found for the RoomId {RoomId}", id);
        return Refused(ResultsFromBooking.NotFoundRoom);
    }

    // A booking the student may not use: 404 when it's hidden from them, otherwise 403. Logged as in Subapp 1.
    private ObjectResult BookingRefused(int id, BookingAccess access)
    {
        if (access == BookingAccess.Hidden)
            _logger.LogWarning("[BookingsController] Booking not found for the BookingId {BookingId}", id);
        else
            _logger.LogWarning("[BookingsController] Access denied as {Access} for the BookingId {BookingId}", access, id);
        return AccessRefused(access);
    }

    /* The booking page's answer, for GET and after a saved edit. The flags follow Subapp 1's booking page:
       - CanEdit: the organiser, until the booking ends
       - RoomAndTimeLocked: once it has started or anyone has checked in, Edit booking keeps the room and time (D08)
       - CanCancel: the organiser, before the start
       - CanEnd: the organiser, from the start until the end
       Attendance is the student's attendance card, with Subapp 1's rules (AttendanceCards). */
    private async Task<BookingResponse> ToResponse(Booking booking, bool isOrganiser, int studentId, DateTime nowUtc)
    {
        var started = booking.StartUtc <= nowUtc;
        var ended = ParticipationRules.EffectiveEndUtc(booking) <= nowUtc;
        var records = (await _attendanceRecords.GetAttendanceForBooking(booking.BookingId)).ToList();
        var anyoneCheckedIn = records.Count > 0;
        var own = await _participants.FindParticipation(booking.BookingId, studentId);

        return new BookingResponse
        {
            BookingId = booking.BookingId,
            Title = booking.Title,
            Description = booking.Description,
            StartUtc = booking.StartUtc,
            EndUtc = booking.EndUtc,
            Visibility = booking.Visibility,
            ActivityProgramme = booking.ActivityProgramme,
            CourseCode = booking.CourseCode,
            OrganiserName = booking.OrganiserStudent?.Name,
            Room = ToRoom(booking.Room),
            Access = isOrganiser ? BookingRole.Organiser : BookingRole.Member,
            CanEdit = isOrganiser && !ended,
            RoomAndTimeLocked = started || anyoneCheckedIn,
            CanCancel = isOrganiser && !started,
            CanEnd = isOrganiser && started && !ended,
            Attendance = AttendanceCards.For(booking, studentId, own, records, nowUtc)
        };
    }

    // The Members tab's answer, for GET and after an invitation.
    private async Task<BookingMembersResponse> ToMembers(Booking booking, BookingAccess access, int studentId, DateTime nowUtc)
    {
        // A deleted account's row has no student. It holds no seat and isn't listed.
        var rows = (await _participants.GetParticipantsForBooking(booking.BookingId)).Where(p => p.Student != null).ToList();
        return new BookingMembersResponse
        {
            SeatsReserved = rows.Count(p => ParticipationRules.HoldsSeat(p, booking, nowUtc)),
            Capacity = booking.Room.Capacity,
            // The organiser first. The others keep the repository's order: earliest joined first.
            Members = rows.Where(p => p.Status == ParticipantStatus.Joined)
                .OrderBy(p => p.StudentId != booking.OrganiserStudentId)
                .Select(p => new BookingMember
                {
                    Name = p.Student!.Name,
                    Role = p.StudentId == booking.OrganiserStudentId ? BookingRole.Organiser : BookingRole.Member,
                    IsYou = p.StudentId == studentId
                }).ToList(),
            // In the repository's order, which for invitations is the order they were sent.
            Invited = rows.Where(p => p.Status == ParticipantStatus.Invited && !ParticipationRules.IsExpiredInvitation(p, booking, nowUtc))
                .Select(p => new BookingInvitee { Name = p.Student!.Name }).ToList(),
            CanInvite = access == BookingAccess.Organiser && ParticipationRules.IsOpen(booking, nowUtc)
        };
    }

    private static BookingListItem ToListItem(Booking booking) => new()
    {
        BookingId = booking.BookingId,
        Title = booking.Title,
        RoomName = booking.Room.Name,
        Campus = booking.Room.Campus,
        StartUtc = booking.StartUtc,
        EndUtc = booking.EndUtc
    };

    private static BookingRoom ToRoom(Room room) => new()
    {
        RoomId = room.RoomId,
        Name = room.Name,
        Campus = room.Campus,
        Building = room.Building,
        Floor = room.Floor,
        Capacity = room.Capacity,
        Equipment = EquipmentOptions.All.Where(room.Equipment.Contains).ToList(), // In the filter's fixed order, as in Subapp 1
        FloorPlan = FloorPlans.For(room)
    };
}
