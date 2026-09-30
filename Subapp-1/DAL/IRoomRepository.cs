using RoomBooking.Models;

namespace RoomBooking.DAL;

public interface IRoomRepository
{
    Task<IEnumerable<Room>?> GetAllRooms();
    Task<Room?> GetById(int id);

    Task<IEnumerable<Room>?> GetAvailableRooms(DateTime startTime, DateTime endTime);
}