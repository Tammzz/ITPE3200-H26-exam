namespace RoomBooking.Models;

public class Message
{
    public int MessageId { get; set; }
    public int BookingId { get; set; }
    // public int? StudentId {get; set;} and Sender navProperty needed as well which can also be null if user deletes account

    //Set a max length on how long a message can be? For instance Required, StringLength(500). 
    public string Content { get; set; } = string.Empty;
    public DateTime SentUtc { get; set; }
    public DateTime? EditedUtc { get; set; } //can be null because one does not neccesarilly have to edit message
    public Booking Booking { get; set; } = default!;

    // public Student? Student {get; set;} 


}