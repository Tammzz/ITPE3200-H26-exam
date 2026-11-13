using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using RoomBooking.Models;

namespace RoomBooking.DAL;

public class ParticipantRepository : IParticipantRepository
{
    private readonly RoomBookingDbContext _db;
    private readonly ILogger<ParticipantRepository> _logger;

    public ParticipantRepository(RoomBookingDbContext db, ILogger<ParticipantRepository> logger)
    {
        _db = db;
        _logger = logger;
    }

    //Starts a transaction for a participation change made of several steps, for example checking for a free seat and then saving the row.
    //Every repository shares the same DbContext in a request, so this transaction also covers booking and attendance writes.
    //Start only one per request: a second StartTransaction while one is open fails.
    public Task<IDbContextTransaction> StartTransaction() => _db.Database.BeginTransactionAsync();

    //One student's row on one booking, or null. Tracked, so the service can change or remove this same row afterwards.
    public async Task<BookingParticipant?> FindParticipation(int bookingId, int studentId)
    {
        try
        {
            return await _db.BookingParticipants
                .FirstOrDefaultAsync(p => p.BookingId == bookingId && p.StudentId == studentId);
        }
        catch (Exception e)
        {
            _logger.LogError("[ParticipantRepository] FirstOrDefaultAsync() failed in FindParticipation() for the BookingId {BookingId} and StudentId {StudentId}, error message: {ErrorMessage}", bookingId, studentId, e.Message);
            throw;
        }
    }

    //Every row on one booking: members, pending and expired invitations, and deleted users.
    //Includes each student's details for showing names. Earliest joined first, which is the handover order (D18).
    //Rows with no join time come last, including pending invitations. Equal times go by the lowest row ID.
    public async Task<IEnumerable<BookingParticipant>> GetParticipantsForBooking(int bookingId)
    {
        try
        {
            return await _db.BookingParticipants.AsNoTracking()
                .Include(p => p.Student)
                .Where(p => p.BookingId == bookingId)
                .OrderBy(p => p.JoinedUtc == null)
                .ThenBy(p => p.JoinedUtc)
                .ThenBy(p => p.BookingParticipantId)
                .ToListAsync();
        }
        catch (Exception e)
        {
            _logger.LogError("[ParticipantRepository] ToListAsync() failed in GetParticipantsForBooking() for the BookingId {BookingId}, error message: {ErrorMessage}", bookingId, e.Message);
            throw;
        }
    }

    //A student's invitations with the booking and room, for the invitation list in My bookings.
    //Includes expired ones. The service leaves those out with ParticipationRules.
    public async Task<IEnumerable<BookingParticipant>> GetInvitationsForStudent(int studentId, string? search = null, DateTime? fromUtc = null, DateTime? toUtc = null)
    {
        try
        {
            var matching = BookingListFilter.Apply(_db.Bookings, search, fromUtc, toUtc);
            return await _db.BookingParticipants.AsNoTracking()
                .Include(p => p.Booking).ThenInclude(b => b.Room)
                .Where(p => p.StudentId == studentId && p.Status == ParticipantStatus.Invited && matching.Any(b => b.BookingId == p.BookingId))
                .OrderBy(p => p.Booking.StartUtc)
                .ToListAsync();
        }
        catch (Exception e)
        {
            _logger.LogError("[ParticipantRepository] ToListAsync() failed in GetInvitationsForStudent() for the StudentId {StudentId}, error message: {ErrorMessage}", studentId, e.Message);
            throw;
        }
    }

    //Does the student have an active membership in another booking at the same time? Joining or accepting would then be a conflict (D03).
    //Same overlap rule as the booking service: the other booking starts before this one ends and ends after it starts.
    //Checked-out history, ended bookings and the target booking itself do not conflict.
    //Later change: use EarlyEndedUtc ?? EndUtc once early endings are stored (S05T07).
    public async Task<bool> HasJoinedOverlappingBooking(int studentId, int bookingId, DateTime startUtc, DateTime endUtc, DateTime nowUtc)
    {
        try
        {
            return await _db.BookingParticipants.AnyAsync(p =>
                p.StudentId == studentId && p.Status == ParticipantStatus.Joined &&
                p.BookingId != bookingId &&
                p.Booking.EndUtc > nowUtc && //A booking that has already ended is not an active membership, so it never conflicts.
                p.Booking.StartUtc < endUtc && p.Booking.EndUtc > startUtc);
        }
        catch (Exception e)
        {
            _logger.LogError("[ParticipantRepository] AnyAsync() failed in HasJoinedOverlappingBooking() for the StudentId {StudentId} between {StartUtc} and {EndUtc}, error message: {ErrorMessage}", studentId, startUtc, endUtc, e.Message);
            throw;
        }
    }

    //Saves a new row: an invitation, a student joining a public booking, or the organiser.
    //A second row for the same student and booking is rejected by the unique index. The service handles that case.
    public async Task AddParticipation(BookingParticipant participation)
    {
        try
        {
            _db.BookingParticipants.Add(participation);
            await _db.SaveChangesAsync();
        }
        catch (Exception e)
        {
            _logger.LogError("[ParticipantRepository] AddParticipation() failed for the BookingId {BookingId} and StudentId {StudentId}, error message: {ErrorMessage}", participation.BookingId, participation.StudentId, e.Message);
            throw;
        }
    }

    //Accepting an invitation or rejoining after check-out: the same row becomes a membership with a new join time. Takes the tracked row from FindParticipation.
    public async Task MarkJoined(BookingParticipant participation, DateTime joinedUtc)
    {
        try
        {
            participation.Status = ParticipantStatus.Joined;
            participation.JoinedUtc = joinedUtc; // The time the student joined the booking, set to the current UTC time.
            await _db.SaveChangesAsync();
        }
        catch (Exception e)
        {
            _logger.LogError("[ParticipantRepository] MarkJoined() failed for the BookingParticipantId {BookingParticipantId}, error message: {ErrorMessage}", participation.BookingParticipantId, e.Message);
            throw;
        }
    }

    //Declining an invitation, or removing one that has expired. Takes the tracked row from FindParticipation.
    public async Task RemoveParticipation(BookingParticipant participation)
    {
        try
        {
            _db.BookingParticipants.Remove(participation);
            await _db.SaveChangesAsync();
        }
        catch (Exception e)
        {
            _logger.LogError("[ParticipantRepository] RemoveParticipation() failed for the BookingParticipantId {BookingParticipantId}, error message: {ErrorMessage}", participation.BookingParticipantId, e.Message);
            throw;
        }
    }

    //Removes several rows at once, for example the expired invitations the service found with ParticipationRules.
    //Loads them tracked first, like BookingRepository.Delete, so a row the service already loaded is not tracked twice.
    public async Task RemoveParticipationsById(IEnumerable<int> participationIds)
    {
        try
        {
            var ids = participationIds.ToList();
            if (ids.Count == 0) return; //Nothing to remove, so no query is needed.

            var rows = await _db.BookingParticipants.Where(p => ids.Contains(p.BookingParticipantId)).ToListAsync();
            _db.BookingParticipants.RemoveRange(rows);
            await _db.SaveChangesAsync();
        }
        catch (Exception e)
        {
            _logger.LogError("[ParticipantRepository] RemoveParticipationsById() failed for the BookingParticipantIds {BookingParticipantIds}, error message: {ErrorMessage}", participationIds, e.Message);
            throw;
        }
    }

    //Account deletion (spec 03): removes every invitation the student has not answered, expired or not.
    //They leave every invitation list and their seats are free again. Invitations are deleted, never marked declined. Returns how many it removed.
    public async Task<int> RemoveInvitationsForStudent(int studentId)
    {
        try
        {
            var invitations = await _db.BookingParticipants
                .Where(p => p.StudentId == studentId && p.Status == ParticipantStatus.Invited)
                .ToListAsync();
            _db.BookingParticipants.RemoveRange(invitations);
            await _db.SaveChangesAsync();
            return invitations.Count;
        }
        catch (Exception e)
        {
            _logger.LogError("[ParticipantRepository] RemoveInvitationsForStudent() failed for the StudentId {StudentId}, error message: {ErrorMessage}", studentId, e.Message);
            throw;
        }
    }

    //Account deletion (spec 03): the student leaves every booking that has not ended, which frees their seats.
    //The rows stay as CheckedOut history and show as Deleted user once the account is gone. Memberships in ended bookings are left as they are.
    //Returns how many it changed. Later change: use EarlyEndedUtc ?? EndUtc once early endings are stored (S05T07).
    public async Task<int> EndActiveMemberships(int studentId, DateTime nowUtc)
    {
        try
        {
            var memberships = await _db.BookingParticipants
                .Where(p => p.StudentId == studentId && p.Status == ParticipantStatus.Joined && p.Booking.EndUtc > nowUtc)
                .ToListAsync();
            foreach (var membership in memberships) membership.Status = ParticipantStatus.CheckedOut;
            await _db.SaveChangesAsync();
            return memberships.Count;
        }
        catch (Exception e)
        {
            _logger.LogError("[ParticipantRepository] EndActiveMemberships() failed for the StudentId {StudentId}, error message: {ErrorMessage}", studentId, e.Message);
            throw;
        }
    }
}
