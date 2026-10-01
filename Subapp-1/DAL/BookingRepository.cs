using Microsoft.EntityFrameworkCore;
using RoomBooking.Models;

namespace RoomBooking.DAL;

public class BookingRepository : IBookingRepository
{
    private readonly RoomBookingDbContext _db;

    public BookingRepository(RoomBookingDbContext db) //Constructur which is used for getting the relevant DI's 
    {
        _db = db;
        //logger needed 
    }
    
    public async Task<IEnumerable<Booking>> GetAll()
    {
        try
        {
            return await _db.Bookings.Include(b =>
            b.Room).
            OrderBy(i => i.StartUtc).ToListAsync(); //double check 
        }catch(Exception)
        {
            throw;
        }
    }

    public async Task<Booking?> FindBookingById(int id)
    {
        try
        {
            return await _db.Bookings.Include(b => b.Room)
            .FirstOrDefaultAsync(b => b.BookingId == id);
        }
        catch (Exception)
        {
            throw;
        }
    }
    
  public async Task<bool> BookingHasOverlap(int roomId, int? bookingId, DateTime startUtc, DateTime endUtc)
    {
        return  await _db.Bookings.AnyAsync(b =>
            b.RoomId == roomId && bookingId!=b.BookingId && b.StartUtc < endUtc && b.EndUtc > startUtc 
            );
    }


    public async Task<ResultsFromBooking> Create( Booking booking) //need to check overlap domain rule 
    {
        await using var transaction = await _db.Database.BeginTransactionAsync(); //Transaction is for avoiding raceconflict situations when booking

        try
        {
            if (!await _db.Rooms.AnyAsync(b => b.RoomId == booking.RoomId)) return ResultsFromBooking.NotFoundRoom;
            if (await BookingHasOverlap(booking.RoomId, bookingId: null, booking.StartUtc, booking.EndUtc)) return ResultsFromBooking.Clash;
            _db.Bookings.Add(booking); //not async because does not persist to db currently.
            await _db.SaveChangesAsync();
            await transaction.CommitAsync(); //the staged data is actually applied to the db 
            return ResultsFromBooking.Success;
        }
        catch (Exception)
        {            
            throw;
        }
    }
    
    public async Task<ResultsFromBooking> Update(Booking booking) //Overlap domain rule.. 
    {
        await using var transaction = await _db.Database.BeginTransactionAsync();

        try
        {
            if (!await _db.Bookings.AnyAsync(b => b.BookingId == booking.BookingId)) return ResultsFromBooking.BookingNotFound;
            if (!await _db.Rooms.AnyAsync(b => b.RoomId == booking.RoomId)) return ResultsFromBooking.NotFoundRoom;
            if (await BookingHasOverlap(booking.RoomId, booking.BookingId, booking.StartUtc, booking.EndUtc)) return ResultsFromBooking.Clash;
            _db.Bookings.Update(booking);
            await _db.SaveChangesAsync();
            await transaction.CommitAsync();
            return ResultsFromBooking.Success; 
        }
        catch(Exception)
        {
            throw; 
        }
    }

    public async Task<bool> Delete(int id)
    {
        try
        {
            var booking = await _db.Bookings.FindAsync(id);  

            if (booking == null) return false;

            _db.Bookings.Remove(booking);
            await _db.SaveChangesAsync();
            return true;
        }
        catch (Exception)
        {
            throw;
        }
    }

}
