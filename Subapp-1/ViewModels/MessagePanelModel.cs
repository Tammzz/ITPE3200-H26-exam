namespace RoomBooking.ViewModels;

// The three panel types in Figma (Panel / Message). Status: inline information on a grey surface.
// EmptyState: a list with nothing to show, and the 404 and 500 pages. Dialog: a confirmation inside the modal overlay.
public enum MessagePanelType
{
    Status,
    EmptyState,
    Dialog
}

// One action in a message panel. A link by default; IsPost makes it a form that posts to Href
// with the antiforgery token (the dialog's "Delete booking").
public record MessageActionModel(string Label, string Href, bool IsPost = false)
{
    // A disappearing empty-state action can return focus to the control that replaces it.
    public string? FocusFallbackId { get; init; }
}

// Model for the _MessagePanel partial. The first action is shown as the primary button, the second as secondary.
public record MessagePanelModel(MessagePanelType Type, string Title, string Description)
{
    // 1, 2 or 3: the title is the page heading on the error pages and a sub-heading elsewhere.
    public int HeadingLevel { get; init; } = 2;

    // Lines shown above the description, for example the booking a dialog is about.
    public IReadOnlyList<string> Details { get; init; } = [];

    // For a dialog: the title's id, which names the dialog (aria-labelledby), and whether the title takes
    // focus when the page loads.
    public string? TitleId { get; init; }
    public bool FocusTitle { get; init; }

    public MessageActionModel? PrimaryAction { get; init; }
    public MessageActionModel? SecondaryAction { get; init; }
}
