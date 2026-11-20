using RoomBooking.Models;

namespace RoomBooking.DAL;

//The Book a room filters: campus, building, floor, capacity, equipment and Vacant only.
//Room search and activity search both use them, so the two pages cannot drift apart (spec 05).
public static class RoomFilter
{
    public static IQueryable<Room> Apply(IQueryable<Room> rooms, RoomSearch search)
    {
        if (!string.IsNullOrWhiteSpace(search.Campus))
        {
            var campus = search.Campus;
            rooms = rooms.Where(i => i.Campus == campus);
        }
        if (!string.IsNullOrWhiteSpace(search.Building))
        {
            var building = search.Building;
            rooms = rooms.Where(i => i.Building == building);
        }
        if (search.Floor is int floor)
        {
            rooms = rooms.Where(i => i.Floor == floor);
        }
        if (search.MinCapacity is int minCapacity)
        {
            rooms = rooms.Where(i => i.Capacity >= minCapacity);
        }
        foreach (var item in search.Equipment.Distinct()) //One Where per item, so the room must have all of them. Each Contains translates to SQL on SQLite.
        {
            var equipment = item;
            rooms = rooms.Where(i => i.Equipment.Contains(equipment));
        }
        if (search.VacantOnly && search.StartUtc is DateTime startUtc && search.EndUtc is DateTime endUtc)
        {
            rooms = rooms.Where(i => !i.Bookings.Any(b =>
                endUtc > b.StartUtc && startUtc < (b.EarlyEndedUtc ?? b.EndUtc))); //Same overlap rule as GetAvailableRooms.
        }
        return rooms;
    }
}
