using RoomBooking.Models;

namespace RoomBooking.Service;

//The participation rules from the invitations and joining, kept in one place so the participant repository and the services all use the same definitions.
//Each rule takes the current server time as a parameter instead of reading the clock, so tests can choose any time.
public static class ParticipationRules
{
    //Students can join and be invited until the booking ends. Campus blocks never accept members.
    //The actual ending time. A missed attendance deadline only counts once it is saved, so services run the due-release check first.
    public static DateTime EffectiveEndUtc(Booking booking) => booking.EarlyEndedUtc ?? booking.EndUtc;

    public static bool IsOpen(Booking booking, DateTime nowUtc) =>
        booking.Type == BookingType.StudentBooking && nowUtc < EffectiveEndUtc(booking);

    //Sent before the start: expires at the start. Sent at or after the start: expires when the booking ends or is released.
    public static DateTime InvitationExpiresUtc(BookingParticipant participant, Booking booking) =>
        participant.InvitedUtc < booking.StartUtc ? booking.StartUtc : EffectiveEndUtc(booking);

    //An invitation that has run out. It holds no seat and cannot be accepted. The services remove it the next time they touch the booking.
    public static bool IsExpiredInvitation(BookingParticipant participant, Booking booking, DateTime nowUtc) =>
        participant.Status == ParticipantStatus.Invited && nowUtc >= InvitationExpiresUtc(participant, booking);

    //Which rows take a seat: joined members, and invitations that have not expired yet.
    //A checked-out member's seat is free.
    //An expired invitation holds no seat, even before it is cleaned up. Rows of deleted accounts hold no seat.
    public static bool HoldsSeat(BookingParticipant participant, Booking booking, DateTime nowUtc) =>
        participant.StudentId != null &&
        (participant.Status == ParticipantStatus.Joined ||
         (participant.Status == ParticipantStatus.Invited && nowUtc < InvitationExpiresUtc(participant, booking)));

    //Student suggestions under Invite students (D21): the search starts at 3 characters and shows at most 5 students.
    public const int SuggestionMinLength = 3;
    public const int SuggestionLimit = 5;
}
