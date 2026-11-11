namespace RoomBooking.Models;

// One attendance record: a member's check-in time, check-out time, and whether the check-out was automatic or manual. Each record belongs to one BookingParticipant (the one-to-many).
// Records the arrival and departure times of a student during a booking. A booking can have multiple attendances, e.g. if a student leaves and comes back.
public class BookingAttendance
{
    public int BookingAttendanceId { get; set; } // PK
    public int BookingParticipantId { get; set; } // FK to the BookingParticipant entity. Represents the booking participant who this attendance record belongs to.
    public BookingParticipant BookingParticipant { get; set; } = default!; // Every attendance record belongs to a booking participant.

    public DateTime CheckedInUtc { get; set; } // The time the student checked in to the booking.
    public DateTime? CheckedOutUtc { get; set; } // The time the student checked out of the booking. Null if they haven't checked out yet.
    public bool? CheckedOutAutomatically { get; set; } // True if student was automatically checked out at the end of the booking, false if student checked out manually, null if they haven't checked out yet.
}