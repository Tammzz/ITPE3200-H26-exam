using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RoomBooking.DAL;
using RoomBooking.DTOs;
using RoomBooking.Helpers;
using RoomBooking.Models;
using RoomBooking.Service;

namespace RoomBooking.Controllers;

/* Bookings (spec 03, the API contract's Bookings section): My bookings and the booking page, with creating, editing
   and cancelling to follow. BookingService and BookingAccessService do the work with Subapp 1's rules. The student
   always comes from the token. */
[ApiController]
[Route("api/bookings")]
[Authorize]
public class BookingsController : ApiControllerBase
{
    private readonly IBookingRepository _bookings;
    private readonly IBookingAccessService _access;
    private readonly IAttendanceService _attendance; // A due release is saved first, so an ended booking is on the right tab.
    private readonly IAttendanceRepository _attendanceRecords; // Whether anyone has checked in, which locks the room and time.
    private readonly ICurrentStudentService _currentStudent;

    public BookingsController(IBookingRepository bookings, IBookingAccessService access, IAttendanceService attendance,
        IAttendanceRepository attendanceRecords, ICurrentStudentService currentStudent)
    {
        _bookings = bookings;
        _access = access;
        _attendance = attendance;
        _attendanceRecords = attendanceRecords;
        _currentStudent = currentStudent;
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
