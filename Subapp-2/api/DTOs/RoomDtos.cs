using Microsoft.AspNetCore.Mvc;

namespace RoomBooking.DTOs;

/* The date and times every room endpoint takes, and the booking whose room is being changed (Change room on Edit
   booking). The date and times arrive as text, and the controller checks them with Subapp 1's rules and messages. */
public class RoomTimeQuery
{
    [FromQuery(Name = "date")] public string? Date { get; set; }
    [FromQuery(Name = "start")] public string? Start { get; set; }
    [FromQuery(Name = "end")] public string? End { get; set; }
    [FromQuery(Name = "bookingId")] public int? BookingId { get; set; }
}

// GET /api/rooms: the date and times, plus Book a room's filters.
public class RoomSearchQuery : RoomTimeQuery
{
    [FromQuery(Name = "campus")] public string? Campus { get; set; }
    [FromQuery(Name = "building")] public string? Building { get; set; }
    [FromQuery(Name = "floor")] public int? Floor { get; set; }
    [FromQuery(Name = "minSeats")] public int? MinSeats { get; set; }
    [FromQuery(Name = "equipment")] public List<string> Equipment { get; set; } = [];
}

// GET /api/rooms: every room that passes the filters, and how many rooms there are in all ("3 of 5 rooms").
public class RoomSearchResponse
{
    public required int TotalRooms { get; set; }
    public required IReadOnlyList<RoomResponse> Rooms { get; set; }
}

/* A room with that campus day's blocks for its timeline: one result in Book a room, and the room page
   (GET /api/rooms/{id}). Room search always sets IsFree. The room page leaves it null when no times were sent. */
public class RoomResponse
{
    public required int RoomId { get; set; }
    public required string Name { get; set; }
    public required string Campus { get; set; }
    public required string Building { get; set; }
    public required int Floor { get; set; }
    public required int Capacity { get; set; }
    public required IReadOnlyList<string> Equipment { get; set; }
    public required bool? IsFree { get; set; }
    public required IReadOnlyList<TimelineBlock> Blocks { get; set; }
}

/* One block on a room's timeline. A student booking is Booked with no title, so no one's booking is revealed.
   A campus block, such as teaching, an exam or maintenance, is Unavailable with its title. */
public class TimelineBlock
{
    public required TimelineBlockKind Kind { get; set; }
    public required string? Title { get; set; }
    public required DateTime StartUtc { get; set; }
    public required DateTime EndUtc { get; set; }
}

public enum TimelineBlockKind
{
    Booked,
    Unavailable
}
