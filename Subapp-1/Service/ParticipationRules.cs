using RoomBooking.Models;

namespace RoomBooking.Service;

//The participation rules from the invitations and joining, kept in one place so the participant repository and the services all use the same definitions.
//Each rule takes the current server time as a parameter instead of reading the clock, so tests can choose any time.
public static class ParticipationRules
{
    //Students can join and be invited until the booking ends. Campus blocks never accept members.
    //When the ending work (S05T07) adds EarlyEndedUtc, use its ending decision here: EarlyEndedUtc ?? EndUtc,
    //and a missed attendance deadline counts as ended even before the release job runs (D07).
    public static bool IsOpen(Booking booking, DateTime nowUtc) =>
        booking.Type == BookingType.StudentBooking && nowUtc < booking.EndUtc;

    //Sent before the start: expires at the start. Sent at or after the start: expires when the booking ends or is released.
    public static DateTime InvitationExpiresUtc(BookingParticipant participant, Booking booking) =>
        participant.InvitedUtc < booking.StartUtc ? booking.StartUtc : booking.EndUtc;

    //An invitation that has run out. It holds no seat and cannot be accepted. The services remove it the next time they touch the booking.
    public static bool IsExpiredInvitation(BookingParticipant participant, Booking booking, DateTime nowUtc) =>
        participant.Status == ParticipantStatus.Invited && nowUtc >= InvitationExpiresUtc(participant, booking);

    //Which rows take a seat: joined members, and invitations that have not expired yet.
    //Once check-outs are stored (S05T02), only active members hold a seat. A checked-out member's seat is free.
    //An expired invitation holds no seat, even before it is cleaned up. Rows of deleted accounts hold no seat.
    public static bool HoldsSeat(BookingParticipant participant, Booking booking, DateTime nowUtc) =>
        participant.StudentId != null &&
        (participant.Status == ParticipantStatus.Joined ||
         (participant.Status == ParticipantStatus.Invited && nowUtc < InvitationExpiresUtc(participant, booking)));
}
