using Microsoft.EntityFrameworkCore;
using RoomBooking.Models;

namespace RoomBooking.DAL;

public class BookingRepository : IBookingRepository
{
    private readonly RoomBookingDbContext _db;
    private readonly ILogger<BookingRepository> _logger;

    public BookingRepository(RoomBookingDbContext db, ILogger<BookingRepository> logger) //Constructur which is used for getting the relevant DI's 
    {
        _db = db;
        _logger = logger;
    }
    
    public async Task<IEnumerable<Booking>> GetAll()
    {
        try
        {
            return await _db.Bookings.AsNoTracking().Include(b =>
            b.Room).
            OrderBy(i => i.StartUtc).ToListAsync(); //double check 
        }
        catch (Exception e)
        {
            _logger.LogError("[BookingRepository] ToListAsync() failed in GetAll(), error message: {ErrorMessage}", e.Message);
            throw;
        }
    }

    public async Task<IEnumerable<Booking>> GetBookings(BookingListQuery query) //My bookings: one organiser, one tab, optional search and date range.
    {
        try
        {
            var organiser = query.Organiser;
            var nowUtc = query.NowUtc;
            var bookings = _db.Bookings.AsNoTracking().Include(b => b.Room).Where(b => b.Name == organiser && b.Type == BookingType.StudentBooking); //Campus blocks never appear in My bookings.

            bookings = query.Tab == BookingTab.Upcoming
                ? bookings.Where(b => b.EndUtc > nowUtc) //A booking in progress still counts as upcoming.
                : bookings.Where(b => b.EndUtc <= nowUtc);

            if (!string.IsNullOrWhiteSpace(query.Search))
            {
                var pattern = "%" + EscapeLike(query.Search.Trim()) + "%"; //SQLite LIKE ignores case for A–Z only (not æ, ø, å).
                bookings = bookings.Where(b => EF.Functions.Like(b.Title, pattern, "\\") || EF.Functions.Like(b.Room.Name, pattern, "\\"));
            }

            if (query.FromUtc is DateTime fromUtc && query.ToUtc is DateTime toUtc)
            {
                bookings = bookings.Where(b => b.StartUtc < toUtc && b.EndUtc > fromUtc); //Bookings that overlap the chosen range.
            }

            return query.Tab == BookingTab.Upcoming
                ? await bookings.OrderBy(b => b.StartUtc).ToListAsync()
                : await bookings.OrderByDescending(b => b.StartUtc).ToListAsync();
        }
        catch (Exception e)
        {
            _logger.LogError("[BookingRepository] ToListAsync() failed in GetBookings() for the Tab {Tab} between {FromUtc} and {ToUtc}, error message: {ErrorMessage}", query.Tab, query.FromUtc, query.ToUtc, e.Message);
            throw;
        }
    }

    public async Task<Booking?> FindBookingById(int id) //Read-only copy, so a later Update with the same id does not hit a tracking conflict.
    {
        try
        {
            return await _db.Bookings.AsNoTracking().Include(b => b.Room)
            .FirstOrDefaultAsync(b => b.BookingId == id);
        }
        catch (Exception e)
        {
            _logger.LogError("[BookingRepository] FirstOrDefaultAsync() failed in FindBookingById(id) for the BookingId {BookingId}, error message: {ErrorMessage}", id, e.Message);
            throw;
        }
    }
    
  public async Task<bool> BookingHasOverlap(int roomId, int? bookingId, DateTime startUtc, DateTime endUtc)
    {
        return  await _db.Bookings.AnyAsync(b =>
            b.RoomId == roomId && bookingId!=b.BookingId && b.StartUtc < endUtc && b.EndUtc > startUtc 
            );
    }


    //Bookings start and end on the hour or half hour, so the shortest booking is 30 minutes.
    //Oslo is a whole number of hours from UTC, so checking the UTC minutes is the same as checking campus time.
    private static bool IsValidTimeRange(DateTime startUtc, DateTime endUtc)
    {
        static bool OnHalfHour(DateTime t) => t.Minute % 30 == 0 && t.Second == 0 && t.Millisecond == 0;
        return endUtc > startUtc && OnHalfHour(startUtc) && OnHalfHour(endUtc);
    }

    public async Task<ResultsFromBooking> Create( Booking booking) //need to check overlap domain rule 
    {
        if (!IsValidTimeRange(booking.StartUtc, booking.EndUtc)) return ResultsFromBooking.InvalidTimeRange; //The overlap check below only works for a valid range.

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
        catch (Exception e)
        {
            _logger.LogError("[BookingRepository] Booking Create() failed for the BookingId{BookingId} between {StartUtc} and {EndUtc}, error message:  {ErrorMessage}", booking.BookingId, booking.StartUtc, booking.EndUtc, e.Message);
            throw;
        }
    }
    
    public async Task<ResultsFromBooking> Update(Booking booking) //Overlap domain rule.. 
    {
        if (!IsValidTimeRange(booking.StartUtc, booking.EndUtc)) return ResultsFromBooking.InvalidTimeRange;

        await using var transaction = await _db.Database.BeginTransactionAsync();

        try
        {
            var existing = await _db.Bookings.FirstOrDefaultAsync(b => b.BookingId == booking.BookingId); //Tracked, so only the copied fields below are saved.
            if (existing == null) return ResultsFromBooking.BookingNotFound;
            if (!await _db.Rooms.AnyAsync(b => b.RoomId == booking.RoomId)) return ResultsFromBooking.NotFoundRoom;
            if (await BookingHasOverlap(booking.RoomId, booking.BookingId, booking.StartUtc, booking.EndUtc)) return ResultsFromBooking.Clash;

            //Only the fields the edit form changes. Name and BookingId are never taken from a form.
            existing.RoomId = booking.RoomId;
            existing.Title = booking.Title;
            existing.Description = booking.Description;
            existing.StartUtc = booking.StartUtc;
            existing.EndUtc = booking.EndUtc;

            await _db.SaveChangesAsync();
            await transaction.CommitAsync();
            return ResultsFromBooking.Success; 
        }
        catch (Exception e)
        {
            _logger.LogError("[BookingRepository] Update() failed for the BookingId {BookingId} and {RoomId}, between {StartUtc} and {EndUtc}  error meesage:{ErrorMessage}", booking.BookingId,booking.RoomId,  booking.StartUtc, booking.EndUtc, e.Message);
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
        catch (Exception e)
        {
            _logger.LogError("[BookingRepository] Delete() failed for the BookingId {BookingId}, error message: {ErrorMessage}", id, e.Message);
            throw;
        }
    }

    private static string EscapeLike(string text) => //So a search for "50%" or "a_b" is matched literally.
        text.Replace("\\", "\\\\").Replace("%", "\\%").Replace("_", "\\_");

}
