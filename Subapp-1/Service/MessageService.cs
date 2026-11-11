using RoomBooking.DAL;
using RoomBooking.Models;

namespace RoomBooking.Service;

public class MessageService : IMessageService
{
    private readonly IBookingRepository _bookingDb;
    private readonly IParticipantRepository _participantDb;
    private readonly IMessageRepository _messageDb;

    public MessageService(IBookingRepository bookingDb, IParticipantRepository participantDb, IMessageRepository messageDb)
    {
        _bookingDb = bookingDb;
        _participantDb = participantDb;
        _messageDb = messageDb;
    }

    //The chat page: the student's access and, when they may read it, the messages oldest first.
    //Reading saves nothing, so it needs no transaction.
    public async Task<BookingChat> GetChat(int bookingId, int studentId, DateTime nowUtc)
    {
        var booking = await _bookingDb.FindBookingById(bookingId);
        var own = booking == null ? null : await _participantDb.FindParticipation(bookingId, studentId);

        var chat = new BookingChat(GetAccess(booking, own, studentId, nowUtc), [], studentId);
        if (!chat.CanRead) return chat;
        return chat with { Messages = (await _messageDb.GetMessagesForBooking(bookingId)).ToList() };
    }

    //The chat rules in one place, used by the chat page and by every write (spec 06).
    //Who can see the booking matches the activity preview: Public bookings, and Private ones the student organises or has a row in.
    //IsOpen decides the ending. When S05T07 makes it use the actual ending time, chat closes on early endings and releases too.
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
