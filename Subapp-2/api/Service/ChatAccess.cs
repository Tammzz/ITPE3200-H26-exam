namespace RoomBooking.Service;

//What a student may do in one booking's chat (spec 06). The controller turns each value into a page or a status code.
public enum ChatAccess
{
    Hidden, //The booking does not exist, is a campus block, or is hidden from this student (404).
    Denied, //The student can see the booking but is not a member, for example a pending invitee or a student viewing a Public booking (403).
    ReadOnlyCheckedOut, //A former member: reads the chat, and writes again after rejoining.
    ReadOnlyEnded, //The booking has ended: members and former members read the chat, and nobody can write.
    CanWrite //An active member of a booking that has not ended: reads, sends, and edits or deletes their own messages.
}
