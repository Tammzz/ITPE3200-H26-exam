using RoomBooking.Models;

namespace RoomBooking.Service;

//The participation rules from the invitations and joining, kept in one place so the participant repository and the services all use the same definitions.
//Each rule takes the current server time as a parameter instead of reading the clock, so tests can choose any time.
public static class ParticipationRules
{
    //Students can join and be invited until the booking ends. Campus blocks never accept members.
    //When the ending rules (D07) add an early ending, change it here only: use the early end instead of EndUtc.
    public static bool IsOpen(Booking booking, DateTime nowUtc) =>
        booking.Type == BookingType.StudentBooking && nowUtc < booking.EndUtc;

    //Sent before the start: expires at the start. Sent at or after the start: expires when the booking ends.
    public static DateTime InvitationExpiresUtc(BookingParticipant participant, Booking booking) =>
        participant.InvitedUtc < booking.StartUtc ? booking.StartUtc : booking.EndUtc;

    //Which rows take a seat: joined members, and invitations that have not expired yet.
    //An expired invitation holds no seat, even before it is cleaned up. Rows of deleted accounts hold no seat.
    public static bool HoldsSeat(BookingParticipant participant, Booking booking, DateTime nowUtc) =>
        participant.StudentId != null &&
        (participant.Status == ParticipantStatus.Joined ||
         (participant.Status == ParticipantStatus.Invited && nowUtc < InvitationExpiresUtc(participant, booking)));
}
