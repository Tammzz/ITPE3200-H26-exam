namespace RoomBooking.Service;

//What sending, editing or deleting a chat message returns. The controller turns each value into a page or a message (spec 06).
public enum ResultsFromMessage
{
    Sent, //Saved, with the server time as SentUtc.
    Edited, //The new text is saved, with the server time as EditedUtc.
    Deleted, //Removed for everyone.
    Blank, //Nothing left after trimming. Shown as MessageValidator.BlankError (D14). Nothing saved.
    TooLong, //Over 500 characters after trimming. Shown as MessageValidator.TooLongError (D14). Nothing saved.
    BookingNotFound, //The booking does not exist, is a campus block, or is hidden from this student (404).
    MessageNotFound, //No message with that ID in this booking, for example after a repeated Delete (404).
    AccessDenied, //The student can see the booking but not use its chat, or the message is someone else's (403).
    CheckedOut, //A former member: the chat is read-only until they rejoin. Nothing saved.
    BookingEnded //The booking has ended, so nobody can send, edit or delete. Nothing saved.
}
