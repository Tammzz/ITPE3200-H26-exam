using Microsoft.EntityFrameworkCore;
using RoomBooking.Models;
namespace RoomBooking.DAL;

public class RoomRepository : IRoomRepository
{

    private readonly RoomBookingDbContext _db;

    public RoomRepository(RoomBookingDbContext db) //Constructur which is used for getting the relevant DI's 
    {
        _db = db;
        //logger needed 
    }
    public async Task<IEnumerable<Room>> GetAllRooms()
    {
        try
        {
            return await _db.Rooms.Include(i=> i.Bookings).ToListAsync();    
        }catch(Exception)
        {
            throw;
        }
    }

    public async Task<Room?> GetById(int id) //Only get the room, does not load its nav booking property. 
    {
        try
        {
         return await _db.Rooms.FirstOrDefaultAsync(i=> i.RoomId == id);    
        }catch(Exception)
        {
            throw;   
        }
    }

    public async Task<IEnumerable<Room>> GetAvailableRooms(DateTime startUtc, DateTime endUtc)
    {
        try
        {
            return await _db.Rooms.Where(i => !i.Bookings.Any(b => endUtc > b.StartUtc && startUtc < b.EndUtc))
            .OrderBy(i => i.Name).ToListAsync();
        }
        catch(Exception)
        {
            throw;
        }
    }
    public async Task<Room?> GetRoomWithBookings (int roomId, DateTime startUtc, DateTime endUtc) //Gets the rooms details like getById, however returns also the room with x period bookings.
    {
        try
        {
            return await _db.Rooms.Include(i => i.Bookings.Where(i => i.StartUtc < endUtc && i.EndUtc > startUtc)
            .OrderBy(i => i.StartUtc))
            .FirstOrDefaultAsync(i => i.RoomId == roomId);
        }
        catch(Exception)
        {
            throw;
        }
        
    }
}