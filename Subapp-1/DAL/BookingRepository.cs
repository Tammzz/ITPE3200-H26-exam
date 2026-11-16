using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using RoomBooking.Helpers;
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

    public async Task<IEnumerable<Booking>> GetBookings(BookingListQuery query) //My bookings: one student, one tab, optional search and date range.
    {
        try
        {
            var studentId = query.StudentId;
            var nowUtc = query.NowUtc;
            //Bookings the student is or was a member of: any row except a pending invitation, which has its own list.
            var bookings = _db.Bookings.AsNoTracking().Include(b => b.Room)
                .Where(b => b.Type == BookingType.StudentBooking && b.BookingParticipants.Any(p => p.StudentId == studentId && p.Status != ParticipantStatus.Invited));

            // Filter bookings based on their end time.
            // If a booking ended early, use EarlyEndedUtc; otherwise, use its scheduled EndUtc.
            bookings = query.Tab == BookingTab.Upcoming
                // Upcoming: Only include bookings whose end time is still in the future.
                ? bookings.Where(b => (b.EarlyEndedUtc ?? b.EndUtc) > nowUtc)
                // Past: Include bookings whose end time is now or has already passed.
                : bookings.Where(b => (b.EarlyEndedUtc ?? b.EndUtc) <= nowUtc);

            bookings = BookingListFilter.Apply(bookings, query.Search, query.FromUtc, query.ToUtc);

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

    //Public student bookings that have not ended and overlap the window, with their room and participant rows (for seat counts).
    public async Task<IEnumerable<Booking>> SearchPublicActivities(ActivitySearch search, DateTime nowUtc)
    {
        try
        {
            var rooms = RoomFilter.Apply(_db.Rooms, search.ToRoomSearch());
            var bookings = _db.Bookings.AsNoTracking()
                .Include(b => b.Room)
                .Include(b => b.BookingParticipants)
                .Where(b => b.Type == BookingType.StudentBooking && b.Visibility == BookingVisibility.Public && (b.EarlyEndedUtc ?? b.EndUtc) > nowUtc)
                .Where(b => rooms.Any(r => r.RoomId == b.RoomId));

            if (search.StartUtc is DateTime start && search.EndUtc is DateTime end)
                bookings = bookings.Where(b => b.StartUtc < end && (b.EarlyEndedUtc ?? b.EndUtc) > start);
            if (search.Programme is string programme)
                bookings = bookings.Where(b => b.ActivityProgramme == programme);
            if (search.CourseCode is string course)
                bookings = bookings.Where(b => b.CourseCode == course);

            return await bookings.OrderBy(b => b.StartUtc).ThenBy(b => b.BookingId).ToListAsync();
        }
        catch (Exception e)
        {
            _logger.LogError("[BookingRepository] ToListAsync() failed in SearchPublicActivities() for the Search {@Search}, error message: {ErrorMessage}", search, e.Message);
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

    /* The booking pages' read: FindBookingById plus the organiser's Student, for "Booked by".
       Kept separate so the services' reads stay as they are. A null organiser is a deleted account. */
    public async Task<Booking?> FindBookingWithOrganiser(int id)
    {
        try
        {
            return await _db.Bookings.AsNoTracking().Include(b => b.Room).Include(b => b.OrganiserStudent)
            .FirstOrDefaultAsync(b => b.BookingId == id);
        }
        catch (Exception e)
        {
            _logger.LogError("[BookingRepository] FirstOrDefaultAsync() failed in FindBookingWithOrganiser(id) for the BookingId {BookingId}, error message: {ErrorMessage}", id, e.Message);
            throw;
        }
    }

    public async Task Create(Booking booking)
    {
        try
        {
            _db.Bookings.Add(booking); //not async because does not persist to db currently.
            await _db.SaveChangesAsync();
        }
        catch (Exception e)
        {
            _logger.LogError("[BookingRepository] Booking Create() failed for the RoomId {RoomId} between {StartUtc} and {EndUtc}, error message:  {ErrorMessage}", booking.RoomId, booking.StartUtc, booking.EndUtc, e.Message);
            throw;
        }
    }
    public Task<IDbContextTransaction> StartTransaction() => _db.Database.BeginTransactionAsync(); //transaction the service will use

    public async Task Update(Booking booking)
    {
        try
        {
            var existing = await _db.Bookings.FirstOrDefaultAsync(b => b.BookingId == booking.BookingId)  //Tracked, so only the copied fields below are saved.
            ?? throw new InvalidOperationException($"Booking for bookingID:{booking.BookingId} was not found");

            //Only the fields the edit form changes. Name and BookingId are never taken from a form.
            existing.RoomId = booking.RoomId;
            existing.Title = booking.Title;
            existing.Description = booking.Description;
            existing.StartUtc = booking.StartUtc;
            existing.EndUtc = booking.EndUtc;
            existing.Visibility = booking.Visibility;
            existing.ActivityProgramme = booking.ActivityProgramme;
            existing.CourseCode = booking.CourseCode;

            await _db.SaveChangesAsync();
        }
        catch (Exception e)
        {
            _logger.LogError("[BookingRepository] Update() failed for the BookingId {BookingId} and {RoomId}, between {StartUtc} and {EndUtc}  error message:{ErrorMessage}", booking.BookingId, booking.RoomId, booking.StartUtc, booking.EndUtc, e.Message);
            throw;
        }
    }

    public async Task<bool> SetEarlyEndedUtc(int bookingId, DateTime endedUtc)
    {
        try
        {
            var booking = await _db.Bookings.FirstOrDefaultAsync(b => b.BookingId == bookingId);
            if (booking == null) return false;

            booking.EarlyEndedUtc = endedUtc;
            await _db.SaveChangesAsync();
            return true;
        }
        catch (Exception e)
        {
            _logger.LogError("[BookingRepository] SetEarlyEndedUtc() failed for the BookingId {BookingId}, error message: {ErrorMessage}", bookingId, e.Message);
            throw;
        }
    }

    /* Student bookings the release job may still need to change: past their attendance deadline, with attendance rules,
       not already ended early, and one of these:
       - still before the scheduled end, so the deadline check applies;
       - someone is still checked in or an invitation is pending, so the scheduled ending has something to close;
       - nobody ever checked in, so the booking is released at its deadline.
       A booking that ended on schedule with nothing left open drops out, so it is not read again on every run. */
    public async Task<IReadOnlyList<int>> GetBookingIdsDueForRelease(DateTime nowUtc)
    {
        try
        {
            var deadlinePassedForStartsBefore = nowUtc.AddMinutes(-15);
            return await _db.Bookings.AsNoTracking()
                .Where(b => b.Type == BookingType.StudentBooking && b.AttendanceRulesApply && b.EarlyEndedUtc == null &&
                            b.StartUtc <= deadlinePassedForStartsBefore)
                .Where(b => b.EndUtc > nowUtc ||
                            b.BookingParticipants.Any(p => p.Status == ParticipantStatus.Invited ||
                                                           p.Attendances.Any(a => a.CheckedOutUtc == null)) ||
                            !b.BookingParticipants.Any(p => p.Attendances.Any()))
                .Select(b => b.BookingId)
                .ToListAsync();
        }
        catch (Exception e)
        {
            _logger.LogError("[BookingRepository] ToListAsync() failed in GetBookingIdsDueForRelease(), error message: {ErrorMessage}", e.Message);
            throw;
        }
    }

    //Is another booking or campus block using this room right now? Early check-in must wait until the room is free (spec 05).
    //Uses the actual ending time, so a booking that was ended or released no longer holds the room.
    public async Task<bool> IsRoomInUseByAnotherBooking(int roomId, int bookingId, DateTime nowUtc)
    {
        try
        {
            return await _db.Bookings.AnyAsync(b => b.RoomId == roomId && b.BookingId != bookingId &&
                                                    b.StartUtc <= nowUtc && (b.EarlyEndedUtc ?? b.EndUtc) > nowUtc);
        }
        catch (Exception e)
        {
            _logger.LogError("[BookingRepository] AnyAsync() failed in IsRoomInUseByAnotherBooking() for the RoomId {RoomId}, error message: {ErrorMessage}", roomId, e.Message);
            throw;
        }
    }

    //Organiser handover: only changes who organises the booking. False if the booking no longer exists.
    //The service chooses the new organiser. Update() leaves the organiser alone, so handover needs its own write.
    public async Task<bool> ChangeOrganiser(int bookingId, int organiserStudentId)
    {
        try
        {
            var booking = await _db.Bookings.FirstOrDefaultAsync(b => b.BookingId == bookingId); //Tracked, so only this field is saved.
            if (booking == null) return false;

            booking.OrganiserStudentId = organiserStudentId;
            await _db.SaveChangesAsync();
            return true;
        }
        catch (Exception e)
        {
            _logger.LogError("[BookingRepository] ChangeOrganiser() failed for the BookingId {BookingId}, error message: {ErrorMessage}", bookingId, e.Message);
            throw;
        }
    }

    //Does this student organise a booking that has not ended, whether it is upcoming or in progress? It blocks account deletion (spec 03).
    public async Task<bool> OrganisesUnfinishedBooking(int studentId, DateTime nowUtc)
    {
        try
        {
            return await _db.Bookings.AnyAsync(b => b.OrganiserStudentId == studentId && (b.EarlyEndedUtc ?? b.EndUtc) > nowUtc);
        }
        catch (Exception e)
        {
            _logger.LogError("[BookingRepository] AnyAsync() failed in OrganisesUnfinishedBooking() for the StudentId {StudentId}, error message: {ErrorMessage}", studentId, e.Message);
            throw;
        }
    }

    //Call through BookingService.TryCancelBooking, which checks the organiser and the start inside its transaction.
    //The database cascades the delete to the booking's messages, participants and their attendance records.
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

}
