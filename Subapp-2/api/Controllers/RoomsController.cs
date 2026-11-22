using System.Globalization;
using Microsoft.AspNetCore.Mvc;
using RoomBooking.DAL;
using RoomBooking.DTOs;
using RoomBooking.Helpers;
using RoomBooking.Models;
using RoomBooking.Service;

namespace RoomBooking.Controllers;

/* Book a room and the room page (spec 03, the API contract's Rooms and options section). Read-only and open to
   guests: a room's timeline shows that a student booking exists, never its title or its students. With bookingId,
   from Change room on Edit booking, the booking being changed is left out, so its own time reads as free. */
[ApiController]
[Route("api/rooms")]
public class RoomsController : ApiControllerBase
{
    private readonly IRoomRepository _rooms;
    private readonly IAttendanceService _attendance; // A due release is saved first, so a released booking no longer blocks its room.
    private readonly IBookingAccessService _access; // Only for bookingId: the booking being changed must be the student's own.
    private readonly ICurrentStudentService _currentStudent;
    private readonly ILogger<RoomsController> _logger;

    public RoomsController(IRoomRepository rooms, IAttendanceService attendance, IBookingAccessService access,
        ICurrentStudentService currentStudent, ILogger<RoomsController> logger)
    {
        _rooms = rooms;
        _attendance = attendance;
        _access = access;
        _currentStudent = currentStudent;
        _logger = logger;
    }

    /* Book a room: every room that passes the filters, free or not, each with that campus day's blocks. The date and
       times must be readable, on the 30-minute lists and in order. As in Subapp 1, a start that has already passed
       today isn't refused here: the availability check and saving refuse it. */
    [HttpGet]
    public async Task<ActionResult<RoomSearchResponse>> SearchRooms([FromQuery] RoomSearchQuery query)
    {
        var nowUtc = DateTime.UtcNow;
        if (await EditedBookingRefusal(query.BookingId, nowUtc) is ObjectResult refusal)
            return refusal;

        var date = ParseDate(query.Date);
        var start = ParseTime(query.Start);
        var end = ParseTime(query.End);
        var timeErrors = BookingTimeValidator.Validate(date, start, end, CampusTimeConversion.TryToConvertToCampusTime(nowUtc))
            .Where(error => error.Rule != BookingTimeRule.StartPassed)
            .ToDictionary(error => error.Field.ToString(), error => error.Message);
        if (timeErrors.Count > 0)
            return FieldErrors(timeErrors);
        // The checks above make sure all three are set.
        var day = date!.Value;
        var from = start!.Value;
        var to = end!.Value;

        await _attendance.ProcessDueRelease(nowUtc);
        var (dayStartUtc, dayEndUtc) = CampusTimeConversion.CampusDayTimelineRange(day);
        var rooms = (await _rooms.GetRoomsWithBookings(dayStartUtc, dayEndUtc, new RoomSearch
        {
            Campus = query.Campus,
            Building = query.Building,
            Floor = query.Floor,
            MinCapacity = query.MinSeats,
            Equipment = query.Equipment
        })).ToList();
        LeaveOut(rooms, query.BookingId);
        var totalRooms = (await _rooms.GetAllRooms()).Count();

        // The chosen campus times in UTC, to compare with the stored bookings. The conversion only fails inside a clock
        // change at night, which the 08:00–22:00 lists never reach. If it did, no room would count as free, as in Subapp 1.
        var startUtc = default(DateTime);
        var endUtc = default(DateTime);
        var canCheck = CampusTimeConversion.TryConvertToUtc(day.ToDateTime(from), out startUtc)
            && CampusTimeConversion.TryConvertToUtc(day.ToDateTime(to), out endUtc);

        return new RoomSearchResponse
        {
            TotalRooms = totalRooms,
            Rooms = rooms.Select(room => ToResponse(room, canCheck && IsFree(room, startUtc, endUtc))).ToList()
        };
    }

    /* Change room on Edit booking: only the organiser of the booking being changed may use it, with the same answers
       as Edit booking. 404 when the booking is hidden from the student, unknown, or there is no token, and 403 when
       they can see it but don't organise it. Without bookingId there's nothing to check. */
    private async Task<ObjectResult?> EditedBookingRefusal(int? bookingId, DateTime nowUtc)
    {
        if (bookingId is not int id)
            return null;

        // Without a token, the booking is hidden, as it is from a guest in Subapp 1.
        var access = await _currentStudent.GetStudentId(User) is int studentId
            ? (await _access.GetAccess(id, studentId, nowUtc)).Access
            : BookingAccess.Hidden;
        if (access == BookingAccess.Organiser)
            return null;

        _logger.LogWarning("[RoomsController] Room change refused as {Access} for the BookingId {BookingId}", access, id);
        return AccessRefused(access);
    }

    /* a campus date written yyyy-MM-dd and a time written HH:mm. Anything else counts as
       missing, so same as how Subapp 1's "Choose a date." or "Choose a start time.". */
    private static DateOnly? ParseDate(string? text) =>
        DateOnly.TryParseExact(text, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var date) ? date : null;

    private static TimeOnly? ParseTime(string? text) =>
        TimeOnly.TryParseExact(text, "HH:mm", CultureInfo.InvariantCulture, DateTimeStyles.None, out var time) ? time : null;

    // The booking being changed doesn't count against its own room or show as a block, as in Subapp 1.
    private static void LeaveOut(IEnumerable<Room> rooms, int? bookingId)
    {
        if (bookingId is not int id)
            return;
        foreach (var room in rooms)
            room.Bookings = room.Bookings.Where(booking => booking.BookingId != id).ToList();
    }

    // Free at the chosen time: no loaded booking or campus block overlaps it. Subapp 1's rule, and the one saving uses.
    private static bool IsFree(Room room, DateTime startUtc, DateTime endUtc) =>
        !room.Bookings.Any(booking => booking.StartUtc < endUtc && (booking.EarlyEndedUtc ?? booking.EndUtc) > startUtc);

    private static RoomResponse ToResponse(Room room, bool? isFree) => new()
    {
        RoomId = room.RoomId,
        Name = room.Name,
        Campus = room.Campus,
        Building = room.Building,
        Floor = room.Floor,
        Capacity = room.Capacity,
        Equipment = EquipmentOptions.All.Where(room.Equipment.Contains).ToList(), // In the filter's fixed order, as in Subapp 1
        IsFree = isFree,
        Blocks = room.Bookings.Select(ToBlock).ToList()
    };

    // One booking on the timeline. A booking that ended early ends there on the timeline too.
    private static TimelineBlock ToBlock(Booking booking)
    {
        var isStudentBooking = booking.Type == BookingType.StudentBooking;
        return new()
        {
            Kind = isStudentBooking ? TimelineBlockKind.Booked : TimelineBlockKind.Unavailable,
            Title = isStudentBooking ? null : booking.Title,
            StartUtc = booking.StartUtc,
            EndUtc = booking.EarlyEndedUtc ?? booking.EndUtc
        };
    }
}
