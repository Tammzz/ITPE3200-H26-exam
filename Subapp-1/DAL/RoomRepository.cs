using Microsoft.EntityFrameworkCore;
using RoomBooking.Models;
namespace RoomBooking.DAL;

public class RoomRepository : IRoomRepository
{

    private readonly RoomBookingDbContext _db;
    private readonly ILogger<RoomRepository> _logger;

    public RoomRepository(RoomBookingDbContext db, ILogger<RoomRepository> logger) //Constructur which is used for getting the relevant DI's 
    {
        _db = db;
        _logger = logger;
    }
    public async Task<IEnumerable<Room>> GetAllRooms() //Rooms only. Use GetRoomsWithBookings when a day's bookings are needed.
    {
        try
        {
            return await _db.Rooms.AsNoTracking().OrderBy(i => i.Name).ToListAsync();
        }
        catch (Exception e)
        {
            _logger.LogError("[RoomRepository] ToListAsync() failed in GetAllRooms(), error message: {ErrorMessage}", e.Message);
            throw;
        }
    }

    public async Task<Room?> GetById(int id) //Only get the room, does not load its nav booking property. 
    {
        try
        {
            return await _db.Rooms.AsNoTracking().FirstOrDefaultAsync(i => i.RoomId == id);
        }
        catch (Exception e)
        {
            _logger.LogError("[RoomRepository] FirstOrDefaultAsync() failed in GetById(id) for the RoomId {RoomId}, error message: {ErrorMessage}", id, e.Message);
            throw;
        }
    }

    public async Task<IEnumerable<Room>> GetAvailableRooms(DateTime startUtc, DateTime endUtc)
    {
        try
        {
            return await _db.Rooms.AsNoTracking().Where(i => !i.Bookings.Any(b => endUtc > b.StartUtc && startUtc < b.EndUtc))
            .OrderBy(i => i.Name).ToListAsync();
        }
        catch (Exception e)
        {
            _logger.LogError("[RoomRepository] ToListAsync() failed in GetAvailableRooms(startUtc, endUtc) between {StartUtc} and {EndUtc}, error message: {ErrorMessage}", startUtc, endUtc, e.Message);
            throw;
        }
    }
    public async Task<Room?> GetRoomWithBookings (int roomId, DateTime startUtc, DateTime endUtc) //Gets the rooms details like getById, however returns also the room with x period bookings.
    {
        try
        {
            return await _db.Rooms.AsNoTracking().Include(i => i.Bookings.Where(i => i.StartUtc < endUtc && i.EndUtc > startUtc)
            .OrderBy(i => i.StartUtc))
            .FirstOrDefaultAsync(i => i.RoomId == roomId);
        }
        catch (Exception e)
        {
            _logger.LogError("[RoomRepository] FirstOrDefaultAsync() failed in GetRoomWithBookings(roomId, startUtc, endUtc) for the RoomId {RoomId} between {StartUtc} and {EndUtc}, error message: {ErrorMessage}", roomId, startUtc, endUtc, e.Message);
            throw;
        }
        
    }

    public async Task<IEnumerable<string>> GetCampuses()
    {
        try
        {
            return await _db.Rooms.AsNoTracking().Select(i => i.Campus).Distinct().OrderBy(c => c).ToListAsync();
        }
        catch (Exception e)
        {
            _logger.LogError("[RoomRepository] ToListAsync() failed in GetCampuses(), error message: {ErrorMessage}", e.Message);
            throw;
        }
    }

    public async Task<IEnumerable<string>> GetBuildings(string campus) //Only the buildings on the chosen campus.
    {
        try
        {
            return await _db.Rooms.AsNoTracking().Where(i => i.Campus == campus)
            .Select(i => i.Building).Distinct().OrderBy(b => b).ToListAsync();
        }
        catch (Exception e)
        {
            _logger.LogError("[RoomRepository] ToListAsync() failed in GetBuildings(campus) for the Campus {Campus}, error message: {ErrorMessage}", campus, e.Message);
            throw;
        }
    }

    public async Task<IEnumerable<int>> GetFloors(string campus, string building) //Only the floors in the chosen building.
    {
        try
        {
            return await _db.Rooms.AsNoTracking().Where(i => i.Campus == campus && i.Building == building)
            .Select(i => i.Floor).Distinct().OrderBy(f => f).ToListAsync();
        }
        catch (Exception e)
        {
            _logger.LogError("[RoomRepository] ToListAsync() failed in GetFloors(campus, building) for the Campus {Campus} and Building {Building}, error message: {ErrorMessage}", campus, building, e.Message);
            throw;
        }
    }

    public async Task<IEnumerable<Room>> SearchRooms(RoomSearch search) //Rooms only, filtered. Used for the room results and the Filters (n) count.
    {
        try
        {
            return await ApplyFilters(_db.Rooms.AsNoTracking(), search).OrderBy(i => i.Name).ToListAsync();
        }
        catch (Exception e)
        {
            _logger.LogError("[RoomRepository] ToListAsync failed in SearchRooms(search) for the Search {@Search}, error message: {ErrorMessage}",search,e.Message);
            throw;
        }
    }

    public async Task<IEnumerable<Room>> GetRoomsWithBookings(DateTime dayStartUtc, DateTime dayEndUtc, RoomSearch search) //Desktop timeline: filtered rooms, each with only that day's bookings.
    {
        try
        {
            return await ApplyFilters(_db.Rooms.AsNoTracking(), search)
            .Include(i => i.Bookings.Where(b => b.StartUtc < dayEndUtc && b.EndUtc > dayStartUtc).OrderBy(b => b.StartUtc))
            .OrderBy(i => i.Name).ToListAsync();
        }
        catch (Exception e)
        {
            _logger.LogError("[RoomRepository] ToListAsync() failed in GetRoomsWithBookings(dayStartUtc, dayEndUtc, search) for the Search {@Search}, between {DayStartUtc} and {DayEndUtc}, error message: {ErrorMessage}", search, dayStartUtc, dayEndUtc, e.Message);
            throw;
        }
    }

    private static IQueryable<Room> ApplyFilters(IQueryable<Room> rooms, RoomSearch search)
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
            rooms = rooms.Where(i => !i.Bookings.Any(b => endUtc > b.StartUtc && startUtc < b.EndUtc)); //Same overlap rule as GetAvailableRooms.
        }
        return rooms;
    }
}