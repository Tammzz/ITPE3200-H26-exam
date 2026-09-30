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
    public async Task<IEnumerable<Room>?> GetAllRooms()
    {
        try
        {
            return await _db.Rooms.Include(i=> i.Bookings).ToListAsync();    
        }catch(Exception e)
        {
            return null;
        }
    }

    public async Task<Room?> GetById(int id)
    {
        try
        {
         return await _db.Rooms.FirstOrDefaultAsync(i => i.RoomId == id);    
        }catch(Exception e)
        {
            return null;   
        }
    }

    public async Task<IEnumerable<Room>?> GetAvailableRooms(DateTime startUtc, DateTime endUtc )
    {
        try
        {
            return await _db.Rooms.Where(i => !i.Bookings.Any(b => endUtc > b.StartUtc && startUtc < b.EndUtc))
            .OrderBy(i => i.Name).ToListAsync();   
        }
        catch
        {
            return null;           
        }
    }
}