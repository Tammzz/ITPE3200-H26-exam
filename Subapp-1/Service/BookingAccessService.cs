using RoomBooking.DAL;
using RoomBooking.Models;

namespace RoomBooking.Service;

/* The booking pages' access rule. Who can see a booking matches the chat and the activity preview: Public bookings,
   and Private ones the student organises or has a row in. An expired invitation counts as no row.
   Seeing a booking is not the same as opening it: only members and the organiser open the booking page.
   Invitees and other students on Public bookings (Denied) get the invitation or activity preview instead of the
   Overview, and 403 on the Members and Chat tabs. */
public class BookingAccessService : IBookingAccessService
{
    private readonly IBookingRepository _bookings;
    private readonly IParticipantRepository _participants;

    public BookingAccessService(IBookingRepository bookings, IParticipantRepository participants)
    {
        _bookings = bookings;
        _participants = participants;
    }

    public async Task<BookingAccessResult> GetAccess(int bookingId, int studentId, DateTime nowUtc)
    {
        var booking = await _bookings.FindBookingWithOrganiser(bookingId);
        if (booking == null || booking.Type != BookingType.StudentBooking) return new(BookingAccess.Hidden, null);
        if (booking.OrganiserStudentId == studentId) return new(BookingAccess.Organiser, booking);

        var own = await _participants.FindParticipation(bookingId, studentId);
        if (own != null && ParticipationRules.IsExpiredInvitation(own, booking, nowUtc)) own = null;
        if (own?.Status is ParticipantStatus.Joined or ParticipantStatus.CheckedOut) return new(BookingAccess.Member, booking);
        if (own != null || booking.Visibility == BookingVisibility.Public) return new(BookingAccess.Denied, booking);
        return new(BookingAccess.Hidden, null);
    }
}
