using RoomBooking.DAL;
using RoomBooking.Models;

namespace RoomBooking.Service;

public class ActivityDiscoveryService : IActivityDiscoveryService
{
    private readonly IBookingRepository _bookingDb;
    private readonly IParticipantRepository _participantDb;
    private readonly IAttendanceService _attendance;

    public ActivityDiscoveryService(IBookingRepository bookingDb, IParticipantRepository participantDb,
        IAttendanceService attendance)
    {
        _bookingDb = bookingDb;
        _participantDb = participantDb;
        _attendance = attendance;
    }

    //Public activities for Join a room, soonest first. Seats use the same rule as invitations and joining, so the
    //count matches what joining will check. A full activity is still listed: a seat may free up before the student tries.
    public async Task<IReadOnlyList<ActivityPreview>> SearchActivities(ActivitySearch search, DateTime nowUtc)
    {
        await _attendance.ProcessDueRelease(nowUtc);
        return (await _bookingDb.SearchPublicActivities(search, nowUtc)).Select(b => ToPreview(b, nowUtc)).ToList();
    }

    //One activity as this student may see it before joining. Null when the booking is hidden from them, which the page shows as 404 (spec 03).
    //Public: any signed-in student. Private: only its organiser, members, former members and students with an unexpired invitation.
    public async Task<ActivityPreviewResult?> GetActivityPreview(int bookingId, int studentId, DateTime nowUtc)
    {
        await _attendance.ProcessDueRelease(nowUtc);
        var booking = await _bookingDb.FindBookingById(bookingId); //Includes the room.
        if (booking == null || booking.Type != BookingType.StudentBooking) return null;

        var participants = (await _participantDb.GetParticipantsForBooking(bookingId)).ToList();
        var own = participants.FirstOrDefault(p => p.StudentId == studentId);
        if (own != null && ParticipationRules.IsExpiredInvitation(own, booking, nowUtc)) own = null; //An expired invitation gives no access.

        var canSee = booking.Visibility == BookingVisibility.Public || own != null || booking.OrganiserStudentId == studentId;
        if (!canSee) return null;

        booking.BookingParticipants = participants; //For the seat count.
        return new ActivityPreviewResult(ToPreview(booking, nowUtc), own?.Status, ParticipationRules.IsOpen(booking, nowUtc));
    }

    private static ActivityPreview ToPreview(Booking b, DateTime nowUtc) =>
        new(b.BookingId, b.Title, b.Room.Name, b.Room.Campus, b.Room.Building, b.Room.Floor, b.StartUtc, b.EndUtc,
            b.ActivityProgramme, b.CourseCode,
            b.BookingParticipants.Count(p => ParticipationRules.HoldsSeat(p, b, nowUtc)), b.Room.Capacity);
}
