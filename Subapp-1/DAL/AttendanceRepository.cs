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

    //The member's open attendance record, or null if they are not checked in. Tracked, so check-out can close this same row.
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

    //Every attendance record for one booking, earliest first, with its member and student. Open records have no CheckedOutUtc.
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
    //A booking past its end time no longer holds the room, even before cleanup closes its attendance records (spec 05).
    //exceptBookingId leaves out the booking being checked, so its own members do not count.
    public async Task<bool> IsRoomOccupied(int roomId, DateTime nowUtc, int? exceptBookingId = null)
    {
        try
        {
            return await _db.BookingAttendances.AnyAsync(a =>
                a.CheckedOutUtc == null &&
                (a.BookingParticipant.Booking.EarlyEndedUtc ?? a.BookingParticipant.Booking.EndUtc) > nowUtc &&
                a.BookingParticipant.Booking.RoomId == roomId &&
                a.BookingParticipant.BookingId != exceptBookingId);
        }
        catch (Exception e)
        {
            _logger.LogError("[AttendanceRepository] AnyAsync() failed in IsRoomOccupied() for the RoomId {RoomId}, error message: {ErrorMessage}", roomId, e.Message);
            throw;
        }
    }

    //Is this student checked in anywhere right now? It blocks account deletion until they check out (spec 03).
    //Like IsRoomOccupied, a booking past its end time no longer counts, even before cleanup closes its attendance records (spec 05).
    public async Task<bool> IsStudentCheckedIn(int studentId, DateTime nowUtc)
    {
        try
        {
            return await _db.BookingAttendances.AnyAsync(a =>
                a.CheckedOutUtc == null &&
                a.BookingParticipant.StudentId == studentId &&
                (a.BookingParticipant.Booking.EarlyEndedUtc ?? a.BookingParticipant.Booking.EndUtc) > nowUtc);
        }
        catch (Exception e)
        {
            _logger.LogError("[AttendanceRepository] AnyAsync() failed in IsStudentCheckedIn() for the StudentId {StudentId}, error message: {ErrorMessage}", studentId, e.Message);
            throw;
        }
    }

    //Check-in: starts a new attendance record. If the member is already checked in, it returns the open record instead of adding another (D18).
    public async Task<BookingAttendance> StartAttendance(int participantId, DateTime checkedInUtc)
    {
        try
        {
            var open = await FindOpenAttendance(participantId);
            if (open != null) return open;

            var attendance = new BookingAttendance { BookingParticipantId = participantId, CheckedInUtc = checkedInUtc };
            _db.BookingAttendances.Add(attendance);
            await _db.SaveChangesAsync();
            return attendance;
        }
        catch (Exception e)
        {
            _logger.LogError("[AttendanceRepository] StartAttendance() failed for the BookingParticipantId {BookingParticipantId}, error message: {ErrorMessage}", participantId, e.Message);
            throw;
        }
    }

    //Manual check-out: closes this one attendance record and changes the member to CheckedOut in one save, which frees their seat. Takes the tracked row from FindParticipation.
    //False if the record is already closed, missing or another member's, and then nothing changes, so an old page cannot close a later record (D18).
    public async Task<bool> CheckOutMember(BookingParticipant participation, int bookingAttendanceId, DateTime checkedOutUtc)
    {
        try
        {
            var attendance = await _db.BookingAttendances.FirstOrDefaultAsync(a =>
                a.BookingAttendanceId == bookingAttendanceId && a.BookingParticipantId == participation.BookingParticipantId && a.CheckedOutUtc == null);
            if (attendance == null) return false;

            attendance.CheckedOutUtc = checkedOutUtc;
            attendance.CheckedOutAutomatically = false;
            participation.Status = ParticipantStatus.CheckedOut;
            await _db.SaveChangesAsync();
            return true;
        }
        catch (Exception e)
        {
            _logger.LogError("[AttendanceRepository] CheckOutMember() failed for the BookingAttendanceId {BookingAttendanceId}, error message: {ErrorMessage}", bookingAttendanceId, e.Message);
            throw;
        }
    }

    //A booking ending: closes every attendance record still open, marked as automatic. Records already closed keep their times. Returns how many it closed.
    public async Task<int> CloseOpenAttendanceForBooking(int bookingId, DateTime checkedOutUtc)
    {
        try
        {
            var open = await _db.BookingAttendances
                .Include(a => a.BookingParticipant)
                .Where(a => a.BookingParticipant.BookingId == bookingId && a.CheckedOutUtc == null)
                .ToListAsync();
            foreach (var attendance in open)
            {
                attendance.CheckedOutUtc = checkedOutUtc;
                attendance.CheckedOutAutomatically = true;
                attendance.BookingParticipant.Status = ParticipantStatus.CheckedOut;
            }
            await _db.SaveChangesAsync();
            return open.Count;
        }
        catch (Exception e)
        {
            _logger.LogError("[AttendanceRepository] CloseOpenAttendanceForBooking() failed for the BookingId {BookingId}, error message: {ErrorMessage}", bookingId, e.Message);
            throw;
        }
    }
}
