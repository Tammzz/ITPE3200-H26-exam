using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RoomBooking.DAL;
using RoomBooking.DTOs;
using RoomBooking.Helpers;
using RoomBooking.Models;
using RoomBooking.Service;

namespace RoomBooking.Controllers;

/* Join a room (spec 04): the activity search and the activity preview, for signed-in students, as in Subapp 1. The
   discovery service decides what a student may see with Subapp 1's rules, and saves a due release first. Joining and
   the Members tab are on BookingsController, because their addresses start with /api/bookings. */
[ApiController]
[Route("api/activities")]
[Authorize]
public class ActivitiesController : ApiControllerBase
{
    private readonly IActivityDiscoveryService _discovery;
    private readonly IBookingRepository _bookings; // The student's own bookings (IsMember), and the booking behind a preview.
    private readonly ICurrentStudentService _currentStudent;
    private readonly ILogger<ActivitiesController> _logger;

    public ActivitiesController(IActivityDiscoveryService discovery, IBookingRepository bookings,
        ICurrentStudentService currentStudent, ILogger<ActivitiesController> logger)
    {
        _discovery = discovery;
        _bookings = bookings;
        _currentStudent = currentStudent;
        _logger = logger;
    }

    /* Join a room: the Public activities that haven't ended and overlap the chosen window, soonest first, including
       full ones, because a seat may free up. The date and times follow the room search's rules, so a start that has
       passed today is accepted: the first search starts at the half hour that is running. Each filter is applied as sent. */
    [HttpGet]
    public async Task<ActionResult<ActivitySearchResponse>> SearchActivities([FromQuery] ActivitySearchQuery query)
    {
        // The token check makes sure the student exists. Null only if the profile is deleted during this request.
        if (await _currentStudent.GetStudentId(User) is not int studentId)
            return Unauthorized();

        // One clock reading for the date check, the search and the seat counts, as in Subapp 1.
        var nowUtc = DateTime.UtcNow;
        var (date, start, end) = QueryTimes.Parse(query.Date, query.Start, query.End);
        var timeErrors = QueryTimes.BrowsingErrors(date, start, end, CampusTimeConversion.TryToConvertToCampusTime(nowUtc));
        if (timeErrors.Count > 0)
            return FieldErrors(timeErrors);

        // The checks above make sure the date and both times are set. A window inside a clock change finds nothing,
        // as in Subapp 1, and the 08:00–22:00 lists never reach one.
        if (QueryTimes.ToUtc(date!.Value, start!.Value, end!.Value) is not { } window)
            return new ActivitySearchResponse { Activities = [] };

        var activities = await _discovery.SearchActivities(new ActivitySearch
        {
            StartUtc = window.StartUtc,
            EndUtc = window.EndUtc,
            Campus = query.Campus,
            Building = query.Building,
            Floor = query.Floor,
            MinCapacity = query.MinSeats,
            Equipment = query.Equipment,
            Programme = query.Programme,
            CourseCode = query.Course
        }, nowUtc);

        // Upcoming holds every booking the student organises or is or was a member of, so those cards open the booking page.
        var ownIds = activities.Count == 0 ? [] : (await _bookings.GetBookings(new BookingListQuery
        {
            StudentId = studentId,
            Tab = BookingTab.Upcoming,
            NowUtc = nowUtc
        })).Select(booking => booking.BookingId).ToHashSet();

        return new ActivitySearchResponse
        {
            Activities = activities.Select(activity => ToListItem(activity, ownIds.Contains(activity.BookingId))).ToList()
        };
    }

    /* The activity preview before joining: a card's details and nothing more, so no members, chat or description.
       Status and the student's own place let the client choose the page, as Subapp 1 does. A booking hidden from the
       student is 404: unknown, a campus block, or Private without the student organising it or having a place in it. */
    [HttpGet("{id:int}")]
    public async Task<ActionResult<ActivityPreviewResponse>> GetActivityPreview(int id)
    {
        if (await _currentStudent.GetStudentId(User) is not int studentId)
            return Unauthorized();

        var nowUtc = DateTime.UtcNow;
        var result = await _discovery.GetActivityPreview(id, studentId, nowUtc);
        if (result == null)
            return ActivityNotFound(id);
        // The booking itself, for how it ended and the organiser's name. Null only if it was cancelled since.
        var booking = await _bookings.FindBookingWithOrganiser(id);
        if (booking == null)
            return ActivityNotFound(id);

        var preview = result.Preview;
        return new ActivityPreviewResponse
        {
            BookingId = preview.BookingId,
            Title = preview.Title,
            RoomName = preview.RoomName,
            Campus = preview.Campus,
            Building = preview.Building,
            Floor = preview.Floor,
            StartUtc = preview.StartUtc,
            EndUtc = preview.EndUtc,
            ActivityProgramme = preview.ActivityProgramme,
            CourseCode = preview.CourseCode,
            SeatsReserved = preview.SeatsReserved,
            Capacity = preview.Capacity,
            IsFull = preview.SeatsReserved >= preview.Capacity, // Subapp 1's "Activity full".
            Status = BookingStatusRules.StatusOf(booking, nowUtc),
            StudentStatus = result.StudentStatus,
            // Only the invitation preview names the organiser. Subapp 1's activity preview doesn't.
            OrganiserName = result.StudentStatus == ParticipantStatus.Invited ? booking.OrganiserStudent?.Name : null
        };
    }

    // Hidden or unknown: 404 BookingNotFound, logged as in Subapp 1.
    private ObjectResult ActivityNotFound(int id)
    {
        _logger.LogWarning("[ActivitiesController] Activity not found for the BookingId {BookingId}", id);
        return Refused(ResultsFromParticipation.BookingNotFound);
    }

    private static ActivityListItem ToListItem(ActivityPreview activity, bool isMember) => new()
    {
        BookingId = activity.BookingId,
        Title = activity.Title,
        RoomName = activity.RoomName,
        Campus = activity.Campus,
        Building = activity.Building,
        Floor = activity.Floor,
        StartUtc = activity.StartUtc,
        EndUtc = activity.EndUtc,
        ActivityProgramme = activity.ActivityProgramme,
        CourseCode = activity.CourseCode,
        SeatsReserved = activity.SeatsReserved,
        Capacity = activity.Capacity,
        IsMember = isMember
    };
}
