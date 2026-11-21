using RoomBooking.Models;

namespace RoomBooking.Service;

//One booking's chat as this student may see it. Messages is empty when they may not read it (Hidden or Denied).
public record BookingChat(ChatAccess Access, IReadOnlyList<Message> Messages, int StudentId)
{
    public bool CanRead => Access is ChatAccess.CanWrite or ChatAccess.ReadOnlyCheckedOut or ChatAccess.ReadOnlyEnded;
    public bool CanWrite => Access == ChatAccess.CanWrite;

    //Whether to show Edit and Delete on a message: only the author's own, and only while they can write. The service checks the same on each write.
    public bool CanChange(Message message) => CanWrite && message.StudentId == StudentId;
}
