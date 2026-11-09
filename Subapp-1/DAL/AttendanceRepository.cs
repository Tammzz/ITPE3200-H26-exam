using Microsoft.EntityFrameworkCore;
using RoomBooking.Models;

namespace RoomBooking.DAL;

public class AttendanceRepository : IAttendanceRepository
{
    private readonly RoomBookingDbContext _db;
    private readonly ILogger<AttendanceRepository> _logger;

    public AttendanceRepository(RoomBookingDbContext db, ILogger<AttendanceRepository> logger)
    {
        _db = db;
        _logger = logger;
    }

    //The member's current visit, or null if they are not checked in. Tracked, so check-out can close this same row.
    public async Task<BookingAttendance?> FindOpenAttendance(int participantId)
    {
        try
        {
            return await _db.BookingAttendances
                .FirstOrDefaultAsync(a => a.BookingParticipantId == participantId && a.CheckedOutUtc == null);
        }
        catch (Exception e)
        {
            _logger.LogError("[AttendanceRepository] FirstOrDefaultAsync() failed in FindOpenAttendance() for the BookingParticipantId {BookingParticipantId}, error message: {ErrorMessage}", participantId, e.Message);
            throw;
        }
    }

    //Every visit to one booking, earliest first, with its member and student. Open visits have no CheckedOutUtc.
    //The service uses this for who is present, the two-person deadline, handover and the D08 lock.
    public async Task<IEnumerable<BookingAttendance>> GetAttendanceForBooking(int bookingId)
    {
        try
        {
            return await _db.BookingAttendances.AsNoTracking()
                .Include(a => a.BookingParticipant).ThenInclude(p => p.Student)
                .Where(a => a.BookingParticipant.BookingId == bookingId)
                .OrderBy(a => a.CheckedInUtc)
                .ThenBy(a => a.BookingAttendanceId)
                .ToListAsync();
        }
        catch (Exception e)
        {
            _logger.LogError("[AttendanceRepository] ToListAsync() failed in GetAttendanceForBooking() for the BookingId {BookingId}, error message: {ErrorMessage}", bookingId, e.Message);
            throw;
        }
    }

    //Is anyone checked in to this room right now? Early check-in and new bookings must respect someone already there (D18).
    //exceptBookingId leaves out the booking being checked, so its own members do not count.
    public async Task<bool> IsRoomOccupied(int roomId, int? exceptBookingId = null)
    {
        try
        {
            return await _db.BookingAttendances.AnyAsync(a =>
                a.CheckedOutUtc == null &&
                a.BookingParticipant.Booking.RoomId == roomId &&
                a.BookingParticipant.BookingId != exceptBookingId);
        }
        catch (Exception e)
        {
            _logger.LogError("[AttendanceRepository] AnyAsync() failed in IsRoomOccupied() for the RoomId {RoomId}, error message: {ErrorMessage}", roomId, e.Message);
            throw;
        }
    }
}
