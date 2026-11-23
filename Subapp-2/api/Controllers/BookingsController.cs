using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RoomBooking.DAL;
using RoomBooking.DTOs;
using RoomBooking.Helpers;
using RoomBooking.Models;
using RoomBooking.Service;

namespace RoomBooking.Controllers;

/* Bookings (spec 03, the API contract's Bookings section): My bookings, the booking page, and Review and Confirm
   booking, with editing and cancelling to follow. BookingService and BookingAccessService do the work with Subapp 1's
   rules, and BookingFormValidator holds its form rules. The student always comes from the token. */
[ApiController]
[Route("api/bookings")]
[Authorize]
public class BookingsController : ApiControllerBase
{
    private readonly IBookingRepository _bookings;
    private readonly IBookingService _bookingService;
    private readonly IRoomRepository _rooms;
    private readonly IBookingAccessService _access;
    private readonly IAttendanceService _attendance; // A due release is saved first, so an ended booking is on the right tab.
    private readonly IAttendanceRepository _attendanceRecords; // Whether anyone has checked in, which locks the room and time.
    private readonly ICurrentStudentService _currentStudent;
    private readonly ILogger<BookingsController> _logger;

    public BookingsController(IBookingRepository bookings, IBookingService bookingService, IRoomRepository rooms,
        IBookingAccessService access, IAttendanceService attendance, IAttendanceRepository attendanceRecords,
        ICurrentStudentService currentStudent, ILogger<BookingsController> logger)
    {
        _bookings = bookings;
        _bookingService = bookingService;
        _rooms = rooms;
        _access = access;
        _attendance = attendance;
        _attendanceRecords = attendanceRecords;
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

    /* The booking page: the organiser and members may open it, and anyone else gets the contract's 404 or 403.
       The flags follow Subapp 1's booking page:
       - CanEdit: the organiser, until the booking ends
       - RoomAndTimeLocked: once it has started or anyone has checked in, Edit booking keeps the room and time (D08)
       - CanCancel: the organiser, before the start
       - CanEnd: the organiser, from the start until the end */
    [HttpGet("{id:int}")]
    public async Task<ActionResult<BookingResponse>> GetBooking(int id)
    {
        if (await _currentStudent.GetStudentId(User) is not int studentId)
            return Unauthorized();

        var nowUtc = DateTime.UtcNow;
        await _attendance.ProcessDueRelease(nowUtc);
        var (access, booking) = await _access.GetAccess(id, studentId, nowUtc);
        if (access is BookingAccess.Hidden or BookingAccess.Denied || booking == null)
            return AccessRefused(access);

        var isOrganiser = access == BookingAccess.Organiser;
        var started = booking.StartUtc <= nowUtc;
        var ended = ParticipationRules.EffectiveEndUtc(booking) <= nowUtc;
        var anyoneCheckedIn = (await _attendanceRecords.GetAttendanceForBooking(id)).Any();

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
            CanEnd = isOrganiser && started && !ended
        };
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
            Description = string.IsNullOrEmpty(request.Description) ? null : request.Description, // As Subapp 1's form saves an empty one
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
