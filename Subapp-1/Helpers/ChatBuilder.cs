using System.Globalization;
using RoomBooking.Models;
using RoomBooking.Service;
using RoomBooking.ViewModels;

namespace RoomBooking.Helpers;

/* Display text for the Chat tab on the booking page (Figma Join a room / chat* and Chat / *).
   The controller passes the chat from IMessageService and the addresses; everything here is in campus time. */
public static class ChatBuilder
{
    // Banners above a read-only chat, and the toast after a deletion.
    public const string CheckedOutNote = "You checked out, so this chat is read-only. Rejoin to send messages.";
    public const string EndedNote = "This booking has ended. You can read the chat, but nobody can send messages.";
    public const string DeletedToast = "Message deleted";

    // Empty chat. Figma only draws it for a student who can write; the read-only text is our own.
    public const string EmptyTitle = "No messages yet";
    public const string EmptyCanWrite = "Start the conversation with the other members.";
    public const string EmptyReadOnly = "Nobody has sent a message in this booking.";

    // The banner that says why the student can't write, or null while they can.
    public static BannerModel? ReadOnlyBanner(ChatAccess access) => access switch
    {
        ChatAccess.ReadOnlyCheckedOut => new BannerModel(BannerType.Information, CheckedOutNote),
        ChatAccess.ReadOnlyEnded => new BannerModel(BannerType.Information, EndedNote),
        _ => null
    };

    /* The messages grouped by the campus day they were sent, oldest first (the service already sorts them).
       editHref and deleteHref give the addresses for a message ID. They are only used on the student's own
       messages while they can write, the same rule the service checks on each edit and delete. */
    public static IReadOnlyList<ChatDayModel> Days(BookingChat chat, Func<int, string> editHref, Func<int, string> deleteHref) =>
        chat.Messages
            .Select(m => (Message: m, Sent: CampusTimeConversion.TryToConvertToCampusTime(m.SentUtc)))
            .GroupBy(m => DateOnly.FromDateTime(m.Sent))
            .Select(day => new ChatDayModel(DayText(day.Key),
                day.Select(m => ToMessage(chat, m.Message, m.Sent, editHref, deleteHref)).ToList()))
            .ToList();

    // The day separator: "Thursday, 1 October". InvariantCulture gives English names on every machine.
    public static string DayText(DateOnly day) => day.ToString("dddd, d MMMM", CultureInfo.InvariantCulture);

    /* The line above the bubble: the sender, "(you)" on the student's own messages, the campus time and
       "Edited" after an edit. A sender who deleted their account shows as Deleted user. */
    private static ChatMessageModel ToMessage(BookingChat chat, Message message, DateTime campusSent,
        Func<int, string> editHref, Func<int, string> deleteHref)
    {
        var own = message.StudentId == chat.StudentId;
        var name = message.Student?.Name ?? BookingDisplay.DeletedUser;
        var sender = $"{name}{(own ? " (you)" : "")} · {campusSent.ToString("HH:mm", CultureInfo.InvariantCulture)}";
        if (message.EditedUtc != null) sender += " · Edited";

        var canChange = chat.CanChange(message);
        return new ChatMessageModel(message.MessageId, sender, message.Content, own)
        {
            EditHref = canChange ? editHref(message.MessageId) : null,
            DeleteHref = canChange ? deleteHref(message.MessageId) : null
        };
    }
}
