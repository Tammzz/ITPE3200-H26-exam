using Microsoft.EntityFrameworkCore;
using RoomBooking.DAL;
using RoomBooking.Models;

namespace RoomBooking.Service;

public class EndingService : IEndingService
{
    private readonly RoomBookingDbContext _db;

    public EndingService(RoomBookingDbContext db) => _db = db;

    public async Task<bool> EnsureActiveInTransaction(int bookingId, DateTime nowUtc)
    {
        RequireTransaction();

        var booking = await _db.Bookings
            .SingleOrDefaultAsync(b => b.BookingId == bookingId);

        if (booking is null ||
            booking.Type != BookingType.StudentBooking ||
            booking.EarlyEndedUtc is not null)
            return false;

        // Migrated historical bookings must not be rewritten by the release logic.
        if (!booking.AttendanceRulesApply)
            return nowUtc < booking.EndUtc;

        var deadline = booking.StartUtc.AddMinutes(15);
        if (deadline < booking.EndUtc &&
            nowUtc >= deadline &&
            !await HadTwoMembersTogether(bookingId, booking.StartUtc, deadline))
        {
            await Finish(booking, deadline, early: true);
            return false;
        }

        if (nowUtc >= booking.EndUtc)
        {
            await Finish(booking, booking.EndUtc, early: false);
            return false;
        }

        return true;
    }

    public async Task EndForInsufficientAttendanceInTransaction(
        int bookingId, DateTime endedUtc)
    {
        RequireTransaction();

        var booking = await _db.Bookings
            .SingleOrDefaultAsync(b => b.BookingId == bookingId);

        if (booking is null ||
            booking.Type != BookingType.StudentBooking ||
            booking.EarlyEndedUtc is not null)
            return;

        var endTime = endedUtc < booking.EndUtc ? endedUtc : booking.EndUtc;
        await Finish(booking, endTime, early: endTime < booking.EndUtc);
    }

    public async Task<EndBookingResult> EndManually(
        int bookingId, int organiserStudentId, DateTime nowUtc)
    {
        await using var transaction = await _db.Database.BeginTransactionAsync();

        var booking = await _db.Bookings
            .SingleOrDefaultAsync(b => b.BookingId == bookingId);

        if (booking is null || booking.Type != BookingType.StudentBooking)
            return EndBookingResult.BookingNotFound;

        if (booking.OrganiserStudentId != organiserStudentId)
        {
            var canSee = booking.Visibility == BookingVisibility.Public ||
                await _db.BookingParticipants.AnyAsync(p =>
                    p.BookingId == bookingId && p.StudentId == organiserStudentId);
            return canSee ? EndBookingResult.AccessDenied : EndBookingResult.BookingNotFound;
        }

        if (!await EnsureActiveInTransaction(bookingId, nowUtc))
        {
            await transaction.CommitAsync();
            return EndBookingResult.AlreadyEnded;
        }

        await Finish(booking, nowUtc, early: true);
        await transaction.CommitAsync();
        return EndBookingResult.Ended;
    }

    public async Task ProcessDueReleases(DateTime nowUtc)
    {
        var bookingIds = await GetDueBookingIds(nowUtc);

        foreach (var bookingId in bookingIds)
        {
            await using var transaction = await _db.Database.BeginTransactionAsync();
            await EnsureActiveInTransaction(bookingId, nowUtc);
            await transaction.CommitAsync();
        }
    }

    public async Task ProcessDueReleasesInTransaction(DateTime nowUtc)
    {
        RequireTransaction();
        var bookingIds = await GetDueBookingIds(nowUtc);

        foreach (var bookingId in bookingIds)
            await EnsureActiveInTransaction(bookingId, nowUtc);
    }

    private Task<List<int>> GetDueBookingIds(DateTime nowUtc)
    {
        var deadlineCutoff = nowUtc.AddMinutes(-15);
        return _db.Bookings
            .AsNoTracking()
            .Where(b => b.Type == BookingType.StudentBooking &&
                        b.AttendanceRulesApply &&
                        b.EarlyEndedUtc == null &&
                        (b.EndUtc <= nowUtc || b.StartUtc <= deadlineCutoff))
            .Select(b => b.BookingId)
            .ToListAsync();
    }

    private async Task<bool> HadTwoMembersTogether(
        int bookingId, DateTime startUtc, DateTime deadlineUtc)
    {
        var visits = await _db.BookingAttendances
            .AsNoTracking()
            .Where(a => a.BookingParticipant.BookingId == bookingId &&
                        a.BookingParticipant.StudentId != null)
            .Select(a => new
            {
                a.CheckedInUtc,
                a.CheckedOutUtc,
                a.BookingParticipant.StudentId
            })
            .ToListAsync();

        for (var i = 0; i < visits.Count; i++)
        for (var j = i + 1; j < visits.Count; j++)
        {
            var a = visits[i];
            var b = visits[j];

            if (a.StudentId == b.StudentId) continue;

            var overlapStart = new[]
            {
                startUtc, a.CheckedInUtc, b.CheckedInUtc
            }.Max();

            var overlapEnd = new[]
            {
                deadlineUtc,
                a.CheckedOutUtc ?? deadlineUtc,
                b.CheckedOutUtc ?? deadlineUtc
            }.Min();

            if (overlapStart < overlapEnd) return true;
        }

        return false;
    }

    private async Task Finish(Booking booking, DateTime endedUtc, bool early)
    {
        if (early)
            booking.EarlyEndedUtc = endedUtc;

        var openVisits = await _db.BookingAttendances
            .Where(a => a.BookingParticipant.BookingId == booking.BookingId &&
                        a.CheckedOutUtc == null)
            .ToListAsync();

        foreach (var visit in openVisits)
        {
            visit.CheckedOutUtc = endedUtc;
            visit.CheckedOutAutomatically = true;
        }

        var invitations = await _db.BookingParticipants
            .Where(p => p.BookingId == booking.BookingId &&
                        p.Status == ParticipantStatus.Invited)
            .ToListAsync();

        _db.BookingParticipants.RemoveRange(invitations);
        await _db.SaveChangesAsync();
    }

    private void RequireTransaction()
    {
        if (_db.Database.CurrentTransaction is null)
            throw new InvalidOperationException(
                "Ending operations must run inside the caller's transaction.");
    }
}