using RoomBooking.Models;

namespace RoomBooking.Helpers;

// The floor-plan illustrations in wwwroot/maps: one per seeded room, exported from the Figma library.
public static class FloorPlans
{
    // The map's file name without ".svg", or null for a room that has no illustration.
    // Building, floor and name must all match, so a room that only shares a name gets no map.
    public static string? For(Room room) => (room.Building, room.Floor, room.Name) switch
    {
        ("Building A", 2, "A-204" or "A-206") or ("Building B", 1, "B-101" or "B-103" or "B-105") => room.Name.ToLowerInvariant(),
        _ => null
    };
}
