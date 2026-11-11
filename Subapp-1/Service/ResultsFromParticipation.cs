namespace RoomBooking.Service;

//What an invitation or a response returns. The controller turns each value into a page or a message (spec 05).
//Joining a public booking adds its own values later.
public enum ResultsFromParticipation
{
    Joined, //A student joined a public booking and now holds a seat.
    Rejoined, //A former member restored their existing membership and seat.
    Invited, //The invitation was saved and reserves a seat.
    Accepted, //The invitation became a membership and keeps its seat.
    Declined, //The invitation was removed and its seat is free again.
    AlreadyMember, //The student is already a member. Nothing changed.
    AlreadyInvited, //The student already has an invitation that has not expired. Nothing changed.
    InvitationPending, //An invitation must be accepted rather than bypassed with Join.
    Full, //Every seat is taken by members or unexpired invitations.
    Conflict, //The student is an active member of another booking at the same time (D03).
    StudentNotFound, //No registered student has that email.
    InvitationNotFound, //This student has no invitation to this booking.
    InvitationExpired, //The invitation ran out. It is removed and its seat is free.
    BookingNotFound, //The booking does not exist, is a campus block, or is hidden from this student (404).
    BookingClosed, //The booking has ended or been released, so nothing can change.
    AccessDenied //The student can see the booking but may not do this, for example a member who is not the organiser trying to invite.
}
