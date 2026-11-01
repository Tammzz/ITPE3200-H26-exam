namespace RoomBooking.Models;

public class Booking
{
    public int BookingId { get; set; }
    public int RoomId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty; //Since we do not have a Student model right now we are using name that is the organizer name. REPLACE WITH organizerId(Which is the studentId)
    public string? Description { get; set; }

    public DateTime StartUtc { get; set; }
    public DateTime EndUtc { get; set; }
    // public DatetTime EndedUtc {get;set;}
    public BookingType Type { get; set; } = BookingType.StudentBooking; //StudentBooking for everything made in the app; other values are campus blocks (see BookingType).

    //public ICollection<Message> Messages { get; set; } = []; Added when with the message migration, when student exists this will be done

    //public ICollection<BookingParticipant> BookingParticipants { get; set; } = []; added when student is implemented

    public Room Room { get; set; } = default!; //Each booking will always have a room so that is why we use default! here 
}



