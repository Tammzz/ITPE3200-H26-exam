namespace RoomBooking.Models;

public class Booking
{
    public int BookingId { get; set; }
    public int RoomId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty; // Who a campus block is for, such as "Campus services". Empty on student bookings, which show the organiser's profile name.
    public int? OrganiserStudentId { get; set; } // Organiser of booking.
    public Student? OrganiserStudent { get; set; } // Details of student who organised the booking.
    public string? Description { get; set; }

    public DateTime StartUtc { get; set; }
    public DateTime EndUtc { get; set; }
    public DateTime? EarlyEndedUtc { get; set; } // UTC time of a manual ending, a check-out that left fewer than two attendees or a missed attendance deadline. Null when the booking runs to its scheduled end.
    /* False for bookings that had already ended when the migration ran, and for the sample bookings seeded on a new database.
       The column has a database default of true, so EF Core does not send false when a booking is added. Use ExecuteUpdate to set false. */
    public bool AttendanceRulesApply { get; set; } = true;
    public BookingType Type { get; set; } = BookingType.StudentBooking; //StudentBooking for everything made in the app; other values are campus blocks (see BookingType).

    public BookingVisibility Visibility { get; set; } = BookingVisibility.Private; //Private unless the organiser chooses this booking to be Public (D15).
    public string? ActivityProgramme { get; set; } //Optional label that describes the activity, not the organiser (D04).
    public string? CourseCode { get; set; } //Optional, and only together with the programme it belongs to, such as "IT2100".

    public ICollection<Message> Messages { get; set; } = []; //The booking's chat.
    public ICollection<BookingParticipant> BookingParticipants { get; set; } = []; //Members and pending invitations, including the organiser.

    public Room Room { get; set; } = default!; //Each booking will always have a room so that is why we use default! here 
}



