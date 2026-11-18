using RoomBooking.DAL;
using RoomBooking.ViewModels;

namespace RoomBooking.Helpers;

// The location filters (campus, building, floor) shared by Book a room and Join a room.
public static class RoomLocationFilters
{
    // Checks campus, building and floor against the rooms, in that order, and returns the options for the three
    // dropdowns. A building belongs to its campus and a floor to its building, so a value that does not fit is
    // dropped, together with everything below it. That happens with a typed address, and without JavaScript
    // when the campus is changed while a building is still chosen.
    public static async Task<(List<string> Campuses, List<string> Buildings, List<int> Floors)> Check(IRoomRepository rooms, RoomFilterInput q)
    {
        var campuses = (await rooms.GetCampuses()).ToList();
        if (q.Campus == null || !campuses.Contains(q.Campus))
        {
            q.Campus = null;
        }

        var buildings = q.Campus == null ? new List<string>() : (await rooms.GetBuildings(q.Campus)).ToList();
        if (q.Building == null || !buildings.Contains(q.Building))
        {
            q.Building = null;
        }

        var floors = q.Building == null ? new List<int>() : (await rooms.GetFloors(q.Campus!, q.Building)).ToList();
        if (q.Floor is not int floor || !floors.Contains(floor))
        {
            q.Floor = null;
        }

        return (campuses, buildings, floors);
    }
}
