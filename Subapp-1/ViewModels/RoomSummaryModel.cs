namespace RoomBooking.ViewModels;

// Model for the _RoomSummary partial (Figma Booking / Room summary, Layout=Plain).
// Equipment must already be in EquipmentOptions.All order. Building is the full name, for example "Building A".
public record RoomSummaryModel(string RoomName, int Seats, IReadOnlyList<string> Equipment, string Campus, string Building, int Floor)
{
    // The room name sits under a section heading ("Your selected room"), so it is an h3 by default.
    public int HeadingLevel { get; init; } = 3;

    // Optional rows, already formatted in campus time. Left out on Add booking details.
    public string? DateText { get; init; }
    public string? TimeText { get; init; }
}
