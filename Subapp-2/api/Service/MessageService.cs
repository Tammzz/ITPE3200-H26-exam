using RoomBooking.DAL;
using RoomBooking.Helpers;
using RoomBooking.Models;

namespace RoomBooking.Service;

public class MessageService : IMessageService
{
    private readonly IBookingRepository _bookingDb;
    private readonly IParticipantRepository _participantDb;
    private readonly IMessageRepository _messageDb;
    private readonly IAttendanceService _attendance;

    public MessageService(IBookingRepository bookingDb, IParticipantRepository participantDb,
        IMessageRepository messageDb, IAttendanceService attendance)
    {
        _bookingDb = bookingDb;
        _participantDb = participantDb;
        _messageDb = messageDb;
        _attendance = attendance;
    }

    //The chat page: the student's access and, when they may read it, the messages oldest first.
    // A due release is processed in the same transaction before access is decided.
    public async Task<BookingChat> GetChat(int bookingId, int studentId, DateTime nowUtc)
    {
        await using var transaction = await _messageDb.StartTransaction();
        var booking = await _bookingDb.FindBookingById(bookingId);
        var own = booking == null ? null : await _participantDb.FindParticipation(bookingId, studentId);
        var access = GetAccess(booking, own, studentId, nowUtc);
        if (access != ChatAccess.Hidden && (own != null || booking?.OrganiserStudentId == studentId))
        {
            await _attendance.ProcessDueReleaseInTransaction(bookingId, nowUtc);
            booking = await _bookingDb.FindBookingById(bookingId);
            own = booking == null ? null : await _participantDb.FindParticipation(bookingId, studentId);
        }

        var chat = new BookingChat(GetAccess(booking, own, studentId, nowUtc), [], studentId);
        if (chat.CanRead)
            chat = chat with { Messages = (await _messageDb.GetMessagesForBooking(bookingId)).ToList() };
        await transaction.CommitAsync();
        return chat;
    }

    //Sends a message as the signed-in student (spec 06, D14). The checks and the save run in one transaction,
    //so a check-out or ending saved at the same time cannot let the message in after access is lost.
    public async Task<ResultsFromMessage> TrySendMessage(int bookingId, int studentId, string? content, DateTime nowUtc)
    {
        await using var transaction = await _messageDb.StartTransaction();

        var refused = await CheckWriteAccess(bookingId, studentId, nowUtc);
        if (refused != null)
        {
            if (refused == ResultsFromMessage.BookingEnded) await transaction.CommitAsync();
            return refused.Value;
        }

        var textRefused = CheckText(content);
        if (textRefused != null) return textRefused.Value;

        await _messageDb.AddMessage(new Message
        {
            BookingId = bookingId,
            StudentId = studentId,
            Content = MessageValidator.Normalise(content),
            SentUtc = nowUtc
        });
        await transaction.CommitAsync();
        return ResultsFromMessage.Sent;
    }

    //Edits the student's own message in this booking (spec 06, D14). The text follows the same rules as sending.
    //A message cannot be edited to blank: the author deletes it instead.
    public async Task<ResultsFromMessage> TryEditMessage(int bookingId, int messageId, int studentId, string? content, DateTime nowUtc)
    {
        await using var transaction = await _messageDb.StartTransaction();

        var refused = await CheckWriteAccess(bookingId, studentId, nowUtc);
        if (refused != null)
        {
            if (refused == ResultsFromMessage.BookingEnded) await transaction.CommitAsync();
            return refused.Value;
        }

        var message = await _messageDb.FindMessage(bookingId, messageId); //Only found through its own booking.
        if (message == null) return ResultsFromMessage.MessageNotFound;
        if (message.StudentId != studentId) return ResultsFromMessage.AccessDenied; //Someone else's message, or a deleted user's.

        var textRefused = CheckText(content);
        if (textRefused != null) return textRefused.Value;

        await _messageDb.EditMessage(message, MessageValidator.Normalise(content), nowUtc);
        await transaction.CommitAsync();
        return ResultsFromMessage.Edited;
    }

    //Deletes the student's own message in this booking for everyone (spec 06).
    public async Task<ResultsFromMessage> TryDeleteMessage(int bookingId, int messageId, int studentId, DateTime nowUtc)
    {
        await using var transaction = await _messageDb.StartTransaction();

        var refused = await CheckWriteAccess(bookingId, studentId, nowUtc);
        if (refused != null)
        {
            if (refused == ResultsFromMessage.BookingEnded) await transaction.CommitAsync();
            return refused.Value;
        }

        var message = await _messageDb.FindMessage(bookingId, messageId);
        if (message == null) return ResultsFromMessage.MessageNotFound;
        if (message.StudentId != studentId) return ResultsFromMessage.AccessDenied;

        await _messageDb.DeleteMessage(message);
        await transaction.CommitAsync();
        return ResultsFromMessage.Deleted;
    }

    //Reads the booking and the student's own row inside the caller's transaction, and applies the same rules as the chat page.
    //Null when the student may write. Otherwise the result to return, with nothing saved.
    private async Task<ResultsFromMessage?> CheckWriteAccess(int bookingId, int studentId, DateTime nowUtc)
    {
        var booking = await _bookingDb.FindBookingById(bookingId);
        var own = booking == null ? null : await _participantDb.FindParticipation(bookingId, studentId);
        var access = GetAccess(booking, own, studentId, nowUtc);
        if (access == ChatAccess.Hidden)
            return ResultsFromMessage.BookingNotFound;
        if (own == null && booking?.OrganiserStudentId != studentId)
            return ResultsFromMessage.AccessDenied;

        if (await _attendance.ProcessDueReleaseInTransaction(bookingId, nowUtc))
            return ResultsFromMessage.BookingEnded;

        return GetAccess(booking, own, studentId, nowUtc) switch
        {
            ChatAccess.Denied => ResultsFromMessage.AccessDenied,
            ChatAccess.ReadOnlyCheckedOut => ResultsFromMessage.CheckedOut,
            ChatAccess.ReadOnlyEnded => ResultsFromMessage.BookingEnded,
            _ => null
        };
    }

    //D14 through MessageValidator, so the service and the input model refuse the same text. Null when the text may be saved.
    private static ResultsFromMessage? CheckText(string? content) => MessageValidator.Validate(content) switch
    {
        null => null,
        MessageValidator.BlankError => ResultsFromMessage.Blank,
        _ => ResultsFromMessage.TooLong
    };

    //The chat rules in one place, used by the chat page and by every write (spec 06).
    //Who can see the booking matches the activity preview: Public bookings, and Private ones the student organises or has a row in.
    //IsOpen decides the ending using the scheduled or recorded ending time.
    private static ChatAccess GetAccess(Booking? booking, BookingParticipant? own, int studentId, DateTime nowUtc)
    {
        if (booking == null || booking.Type != BookingType.StudentBooking) return ChatAccess.Hidden;
        if (own != null && ParticipationRules.IsExpiredInvitation(own, booking, nowUtc)) own = null; //An expired invitation gives no access.

        var canSee = booking.Visibility == BookingVisibility.Public || own != null || booking.OrganiserStudentId == studentId;
        if (!canSee) return ChatAccess.Hidden;
        if (own == null || own.Status == ParticipantStatus.Invited) return ChatAccess.Denied; //Invitees get the preview, not the chat.

        if (!ParticipationRules.IsOpen(booking, nowUtc)) return ChatAccess.ReadOnlyEnded;
        if (own.Status == ParticipantStatus.CheckedOut) return ChatAccess.ReadOnlyCheckedOut;
        return ChatAccess.CanWrite;
    }
}
