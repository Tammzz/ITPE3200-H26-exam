namespace RoomBooking.ViewModels;

// A room's state at the chosen time on the desktop timeline (Figma Room / Timeline header, State).
// Available: free, so it can be selected. Selected: the room the student picked. Unavailable: taken at that time.
public enum RoomAvailability
{
    Available,
    Selected,
    Unavailable
}

// One room on Book a room: the model for the _RoomResult partial (mobile and tablet list) and for a room
// header and its column of blocks on the desktop timeline.
// Equipment is in EquipmentOptions.All order. Building is the full name, for example "Building A".
public record RoomTimelineModel(
    int RoomId,
    string Name,
    string Building,
    int Floor,
    int Seats,
    IReadOnlyList<string> Equipment,
    bool IsFreeAtSelection, // No booking overlaps the chosen start and end.
    string DetailsHref) // The room page, with the chosen date and times.
{
    public RoomAvailability State { get; init; } = RoomAvailability.Unavailable;

    // Book a room with this room selected. Set for an Available room only.
    public string? SelectHref { get; init; }

    // The room's blocks on the chosen day, in time order: bookings, campus blocks and, on the selected room,
    // the chosen time. Filled for the rooms whose timeline is shown.
    public IReadOnlyList<TimelineBlockModel> Blocks { get; init; } = [];

    // The name screen readers get for this room's list of blocks: "A-204, Thu, 1 Oct 2026".
    public string? BlocksLabel { get; init; }
}
