

namespace RoomBooking.Models;

public class BookingParticipant
{
    public int BookingId { get; set; }
    public int StudentId { get; set; }

    //public Booking Booking { get; set; } = default!;
    //public Student Student { get; set; } = default!;
    public ParticipantStatus Status { get; set; } 

    public DateTime? CheckedInUtc { get; set; } //nullable because participant can end up never checking in 
    public DateTime? CheckedOutUtc { get; set; } // if never a student checks in they can never check out so it can be nullable. 
}

// public ICollection<BookingParticipant> Participations {get;set;} = []; Add this to student model when its implemented. 
