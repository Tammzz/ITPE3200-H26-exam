namespace RoomBooking.Models;

public class Booking
{
    public int BookingId { get; set; }
    public int RoomId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty; // Name of the person making the booking, which may be different from the organiser's name.
    public int? OrganiserStudentId { get; set; } // Organiser of booking.
    public Student? OrganiserStudent { get; set; } // Details of student who organised the booking.
    public string? Description { get; set; }

    public DateTime StartUtc { get; set; }
    public DateTime EndUtc { get; set; }
    public BookingType Type { get; set; } = BookingType.StudentBooking; //StudentBooking for everything made in the app; other values are campus blocks (see BookingType).

    //public ICollection<Message> Messages { get; set; } = []; Added when with the message migration, when student exists this will be done

    //public ICollection<BookingParticipant> BookingParticipants { get; set; } = []; added when student is implemented

    public Room Room { get; set; } = default!; //Each booking will always have a room so that is why we use default! here 
}



