using System.Globalization;

namespace RoomBooking.ViewModels;

// The three block styles on a room timeline (Figma Timeline / Event, State).
// Booked: a student booking. Unavailable: a campus block (teaching, exam, maintenance), drawn with the hatch.
// Selected: the time the student has chosen, not yet reserved.
public enum TimelineBlockKind
{
    Booked,
    Unavailable,
    Selected
}

// One block on a room timeline, for the _TimelineEvent partial. Built by RoomSearchBuilder.ToBlocks.
// Label is "Booked" for every student booking (no title or name is shown), the title of a campus block,
// or "Selected". TimeText is the block's own campus time range ("09:00–10:30").
// OffsetHours and LengthHours place the block: hours after 08:00, and how many hours it covers on the grid.
public record TimelineBlockModel(
    TimelineBlockKind Kind,
    string Label,
    string TimeText,
    decimal OffsetHours,
    decimal LengthHours)
{
    // A 30-minute block only has room for its title (Figma: Show time off). Screen readers still get the time.
    public bool ShowTime => LengthHours > 0.5m;

    // The two numbers as CSS values. InvariantCulture keeps the decimal point on every machine;
    // a Norwegian machine would otherwise write "1,5", which CSS cannot read.
    public string OffsetValue => OffsetHours.ToString("0.##", CultureInfo.InvariantCulture);
    public string LengthValue => LengthHours.ToString("0.##", CultureInfo.InvariantCulture);
}

// Model for the _TimelineGrid partial: the hour labels and one column of blocks per room.
// ColumnCount is how many columns the grid has; the columns after the last room stay empty.
public record TimelineGridModel(IReadOnlyList<RoomTimelineModel> Rooms, int ColumnCount)
{
    // The line at each column's left edge. Off on the room page, where the one column has no neighbour.
    public bool Dividers { get; init; } = true;
}
