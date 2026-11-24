using RoomBooking.Service;

namespace RoomBooking.DTOs;

/* GET /api/bookings/{id}/messages: the booking page's Chat tab. Access is CanWrite, ReadOnlyCheckedOut or
   ReadOnlyEnded: the client shows the composer only with CanWrite, and otherwise Subapp 1's notice saying why. */
public class ChatResponse
{
    public required ChatAccess Access { get; set; }
    public required IReadOnlyList<ChatMessage> Messages { get; set; }
}

// A chat message, oldest first. CanChange is true on the student's own messages while they can write.
public class ChatMessage
{
    public required int MessageId { get; set; }
    public required string? SenderName { get; set; }
    public required bool IsMine { get; set; }
    public required string Content { get; set; }
    public required DateTime SentUtc { get; set; }
    public required DateTime? EditedUtc { get; set; }
    public required bool CanChange { get; set; }
}

/* POST /api/bookings/{id}/messages and PUT /api/bookings/{id}/messages/{messageId}. Content isn't required here:
   the service checks the text, so a missing one is blank and gets Subapp 1's message. */
public class ChatMessageRequest
{
    public string? Content { get; set; }
}
