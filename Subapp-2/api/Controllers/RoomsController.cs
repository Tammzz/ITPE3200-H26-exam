using System.Globalization;
using Microsoft.AspNetCore.Mvc;
using RoomBooking.DAL;
using RoomBooking.DTOs;
using RoomBooking.Helpers;
using RoomBooking.Models;
using RoomBooking.Service;

namespace RoomBooking.Controllers;

/* Book a room, the room page and the availability check (spec 03, the API contract's Rooms and options section).
   Read-only and open to guests: a room's timeline shows that a student booking exists, never its title or its
   students. With bookingId, from Change room on Edit booking, the booking being changed is left out, so its own time
   reads as free. */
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
        await _attendance.ProcessDueRelease(nowUtc);

        var (date, start, end) = ParseTimes(query);
        var timeErrors = BrowsingErrors(date, start, end, CampusTimeConversion.TryToConvertToCampusTime(nowUtc));
        if (timeErrors.Count > 0)
            return FieldErrors(timeErrors);
        // The checks above make sure the date and both times are set.
        var day = date!.Value;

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

        var slot = ToUtc(day, start!.Value, end!.Value);
        return new RoomSearchResponse
        {
            TotalRooms = totalRooms,
            Rooms = rooms.Select(room => ToResponse(room, IsFree(room, slot))).ToList()
        };
    }

    /* The room page: one room with a day's timeline. The date is required, with the same rules as the search. The
       times are optional: without them IsFree is null, and when either is sent, both are checked as in the search.
       An unknown room is 404 whatever else was sent, as in Subapp 1. */
    [HttpGet("{id:int}")]
    public async Task<ActionResult<RoomResponse>> GetRoom(int id, [FromQuery] RoomTimeQuery query)
    {
        var nowUtc = DateTime.UtcNow;
        if (await EditedBookingRefusal(query.BookingId, nowUtc) is ObjectResult refusal)
            return refusal;
        await _attendance.ProcessDueRelease(nowUtc);

        var campusNow = CampusTimeConversion.TryToConvertToCampusTime(nowUtc);
        var (date, start, end) = ParseTimes(query);
        var room = await LoadRoom(id, date ?? DateOnly.FromDateTime(campusNow), query.BookingId);
        if (room == null)
            return RoomNotFound(id);

        var timesSent = query.Start != null || query.End != null;
        var timeErrors = BrowsingErrors(date, start, end, campusNow, checkTimes: timesSent);
        if (timeErrors.Count > 0)
            return FieldErrors(timeErrors);

        // The checks above make sure the date is set, and both times whenever either was sent.
        bool? isFree = timesSent ? IsFree(room, ToUtc(date!.Value, start!.Value, end!.Value)) : null;
        return ToResponse(room, isFree);
    }

    /* Continue to booking: whether this room can be booked at this date and time. All of Subapp 1's booking-time rules
       apply, including a start that has already passed, and then the room must be free. Saving checks again. */
    [HttpGet("{id:int}/availability")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> GetRoomAvailability(int id, [FromQuery] RoomTimeQuery query)
    {
        var nowUtc = DateTime.UtcNow;
        if (await EditedBookingRefusal(query.BookingId, nowUtc) is ObjectResult refusal)
            return refusal;
        await _attendance.ProcessDueRelease(nowUtc);

        var campusNow = CampusTimeConversion.TryToConvertToCampusTime(nowUtc);
        var (date, start, end) = ParseTimes(query);
        var room = await LoadRoom(id, date ?? DateOnly.FromDateTime(campusNow), query.BookingId);
        if (room == null)
            return RoomNotFound(id);

        var timeErrors = BookingTimeValidator.Validate(date, start, end, campusNow)
            .ToDictionary(error => error.Field.ToString(), error => error.Message);
        if (timeErrors.Count > 0)
            return FieldErrors(timeErrors);

        return IsFree(room, ToUtc(date!.Value, start!.Value, end!.Value))
            ? NoContent()
            : Refused(ResultsFromBooking.Clash);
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

    // An unknown room: 404 NotFoundRoom, logged as in Subapp 1.
    private ObjectResult RoomNotFound(int id)
    {
        _logger.LogWarning("[RoomsController] Room not found for the RoomId {RoomId}", id);
        return Refused(ResultsFromBooking.NotFoundRoom);
    }

    // One room with the campus day's bookings, leaving out the booking being changed. Null for an unknown room.
    private async Task<Room?> LoadRoom(int id, DateOnly day, int? bookingId)
    {
        var (dayStartUtc, dayEndUtc) = CampusTimeConversion.CampusDayTimelineRange(day);
        var room = await _rooms.GetRoomWithBookings(id, dayStartUtc, dayEndUtc);
        if (room != null)
            LeaveOut([room], bookingId);
        return room;
    }

       /* A campus date written yyyy-MM-dd and a time written HH:mm. Anything else counts as missing, so it gets the
       same message as in Subapp 1: "Choose a date." or "Choose a start time.". */
    private static DateOnly? ParseDate(string? text) =>
        DateOnly.TryParseExact(text, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var date) ? date : null;

    private static TimeOnly? ParseTime(string? text) =>
        TimeOnly.TryParseExact(text, "HH:mm", CultureInfo.InvariantCulture, DateTimeStyles.None, out var time) ? time : null;

    // A request's date and times, each read with the two methods above.
    private static (DateOnly? Date, TimeOnly? Start, TimeOnly? End) ParseTimes(RoomTimeQuery query) =>
        (ParseDate(query.Date), ParseTime(query.Start), ParseTime(query.End));

    /* Subapp 1's date and time rules for looking at rooms: the booking rules, except that a start that has already
       passed today isn't refused (the availability check and saving refuse it). With checkTimes false, for the room
       page without times, only the date is checked. */
    private static Dictionary<string, string> BrowsingErrors(DateOnly? date, TimeOnly? start, TimeOnly? end,
        DateTime campusNow, bool checkTimes = true) =>
        BookingTimeValidator.Validate(date, start, end, campusNow)
            .Where(error => error.Rule != BookingTimeRule.StartPassed && (checkTimes || error.Field == BookingTimeField.Date))
            .ToDictionary(error => error.Field.ToString(), error => error.Message);

    // The chosen campus times in UTC, to compare with the stored bookings. Null only inside a clock change at night,
    // which the 08:00–22:00 lists never reach.
    private static (DateTime StartUtc, DateTime EndUtc)? ToUtc(DateOnly day, TimeOnly start, TimeOnly end) =>
        CampusTimeConversion.TryConvertToUtc(day.ToDateTime(start), out var startUtc)
        && CampusTimeConversion.TryConvertToUtc(day.ToDateTime(end), out var endUtc)
            ? (startUtc, endUtc)
            : null;

    // The booking being changed doesn't count against its own room or show as a block, as in Subapp 1.
    private static void LeaveOut(IEnumerable<Room> rooms, int? bookingId)
    {
        if (bookingId is not int id)
            return;
        foreach (var room in rooms)
            room.Bookings = room.Bookings.Where(booking => booking.BookingId != id).ToList();
    }

    // Free at the chosen time: no loaded booking or campus block overlaps it. Subapp 1's rule, and the one saving uses.
    // Without a time to compare (a clock change), no room counts as free, as in Subapp 1.
    private static bool IsFree(Room room, (DateTime StartUtc, DateTime EndUtc)? slot) =>
        slot is { } chosen
        && !room.Bookings.Any(booking => booking.StartUtc < chosen.EndUtc && (booking.EarlyEndedUtc ?? booking.EndUtc) > chosen.StartUtc);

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
