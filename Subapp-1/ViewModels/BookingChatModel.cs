namespace RoomBooking.ViewModels;

/* The Chat tab on the booking page (Figma Join a room / chat* and Chat / *). The controller builds every text in
   campus time and decides what the student may do, so the view only prints.
   BackLabel and BackHref are the button at the end of the tab, as on the Members tab. */
public record BookingChatModel(string BackLabel, string BackHref)
{
    // The messages grouped by campus day, oldest first. Null when they could not be loaded (Figma chat-load-error).
    public IReadOnlyList<ChatDayModel>? Days { get; init; }
    public bool LoadFailed => Days == null;
    public bool IsEmpty => Days is { Count: 0 };

    // Try again on the load error, and the empty-state description, which depends on whether the student can write.
    public string ChatHref { get; init; } = "";
    public string EmptyDescription { get; init; } = "";

    // Why the chat is read-only (checked out, or the booking has ended). Null while the student can write.
    public BannerModel? Banner { get; init; }

    // The message box at the bottom. Null when the student can't write, so a read-only chat has no composer.
    public ChatComposerModel? Composer { get; init; }

    // The own message being edited in place (Figma chat-editing), or null.
    public ChatEditModel? Editing { get; init; }
}

// One campus day of messages under its separator ("Thursday, 1 October").
public record ChatDayModel(string Day, IReadOnlyList<ChatMessageModel> Messages);

/* One message. Sender is the line above the bubble: "Sara Adams · 12:05", "Miya Cruz (you) · 12:41 · Edited"
   or "Deleted user · 12:20". Own messages sit on the right in the darker bubble. EditHref and DeleteHref are set
   only on the student's own messages while they can write, and open the message menu. */
public record ChatMessageModel(int MessageId, string Sender, string Content, bool Own)
{
    public string? EditHref { get; init; }
    public string? DeleteHref { get; init; }
    public bool HasMenu => EditHref != null && DeleteHref != null;
}

// The composer: where Send posts, the text kept after a refused message, and its error under the row.
public record ChatComposerModel(string SendHref, string? Text, string? Error);

// The edit form in place of an own message: where Save posts, where Cancel goes, the text and its error.
public record ChatEditModel(int MessageId, string SaveHref, string CancelHref, string? Text, string? Error);
