using System.ComponentModel.DataAnnotations;

namespace RoomBooking.Models;

public class Message
{
    public int MessageId { get; set; }
    public int BookingId { get; set; }
    public int? StudentId { get; set; } //The sender. Null after the sender deletes their account; shown as "Deleted user".

    //At most 500 characters after trimming (D14), checked by MessageValidator and the chat input model. No column limit, so no migration.
    public string Content { get; set; } = string.Empty;
    public DateTime SentUtc { get; set; }
    public DateTime? EditedUtc { get; set; } //can be null because one does not neccesarilly have to edit message
    public Booking Booking { get; set; } = default!;
    public Student? Student { get; set; } //The sender's details, for the name shown next to the message.


}