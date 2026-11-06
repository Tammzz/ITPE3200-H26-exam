namespace RoomBooking.Models;

//Junction between Student and Booking (the many-to-many), with its own data: status, invitation time and attendance.
//It has its own key, so the row and its history are kept when a deleted student's StudentId is cleared.
//A unique index on (BookingId, StudentId) still allows only one row per student per booking (see RoomBookingDbContext).
public class BookingParticipant
{
    public int BookingParticipantId { get; set; }

    public int BookingId { get; set; }
    public Booking Booking { get; set; } = default!; //Every participation belongs to a booking.

    public int? StudentId { get; set; } //Null after the student deletes their account; shown as "Deleted user".
    public Student? Student { get; set; }

    public ParticipantStatus Status { get; set; }

    //When the invitation was sent. Sent before the start: it expires at the start. Sent at or after the start:
    //it expires when the booking ends (D02, D13). Null for students who joined a public booking and for the organiser.
    public DateTime? InvitedUtc { get; set; }

    public DateTime? CheckedInUtc { get; set; } //nullable because participant can end up never checking in
    public DateTime? CheckedOutUtc { get; set; } // if never a student checks in they can never check out so it can be nullable.
}
