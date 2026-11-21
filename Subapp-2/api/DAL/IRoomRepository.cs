using RoomBooking.Models;

namespace RoomBooking.DAL;

public interface IRoomRepository
{
    Task<IEnumerable<Room>> GetAllRooms();
    Task<Room?> GetById(int id);

    Task<IEnumerable<Room>> GetAvailableRooms(DateTime startUtc, DateTime endUtc);
    Task<Room?> GetRoomWithBookings (int roomId, DateTime startUtc, DateTime endUtc);

    //Options for the dependent dropdowns: Campus, then Building, then Floor.
    Task<IEnumerable<string>> GetCampuses();
    Task<IEnumerable<string>> GetBuildings(string campus);
    Task<IEnumerable<int>> GetFloors(string campus, string building);

    Task<IEnumerable<Room>> SearchRooms(RoomSearch search);
    Task<IEnumerable<Room>> GetRoomsWithBookings(DateTime dayStartUtc, DateTime dayEndUtc, RoomSearch search);
}