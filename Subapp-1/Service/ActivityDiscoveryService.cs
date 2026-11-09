using RoomBooking.DAL;
using RoomBooking.Models;

namespace RoomBooking.Service;

public class ActivityDiscoveryService : IActivityDiscoveryService
{
    private readonly IBookingRepository _bookingDb;

    public ActivityDiscoveryService(IBookingRepository bookingDb)
    {
        _bookingDb = bookingDb;
    }

    //Public activities for Join a room, soonest first. Seats use the same rule as invitations and joining, so the
    //count matches what joining will check. A full activity is still listed: a seat may free up before the student tries.
    public async Task<IReadOnlyList<ActivityPreview>> SearchActivities(ActivitySearch search, DateTime nowUtc) =>
        (await _bookingDb.SearchPublicActivities(search, nowUtc)).Select(b => ToPreview(b, nowUtc)).ToList();

    private static ActivityPreview ToPreview(Booking b, DateTime nowUtc) =>
        new(b.BookingId, b.Title, b.Room.Name, b.Room.Campus, b.Room.Building, b.Room.Floor, b.StartUtc, b.EndUtc,
            b.ActivityProgramme, b.CourseCode,
            b.BookingParticipants.Count(p => ParticipationRules.HoldsSeat(p, b, nowUtc)), b.Room.Capacity);
}
