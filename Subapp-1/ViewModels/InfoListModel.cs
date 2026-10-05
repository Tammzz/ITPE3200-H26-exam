namespace RoomBooking.ViewModels;

// One icon + text row (Figma Information / Icon + text row). Icon is a sprite id, for example "clock".
public record InfoRowModel(string Icon, string Text)
{
    // Keeps the line breaks in the text, for text the student typed over several lines (a booking description).
    public bool KeepLineBreaks { get; init; }
}

// Model for the _InfoList partial (Figma Information / Icon + text list): an optional title and its rows.
public record InfoListModel(IReadOnlyList<InfoRowModel> Rows)
{
    public string? Title { get; init; }
    public int HeadingLevel { get; init; } = 2;

    // The two Figma modes: Compact removes the row padding, Dividers = false removes the rules.
    public bool Compact { get; init; }
    public bool Dividers { get; init; } = true;
}
