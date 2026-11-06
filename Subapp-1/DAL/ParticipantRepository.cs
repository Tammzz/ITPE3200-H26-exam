using Microsoft.EntityFrameworkCore;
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
    public async Task<IEnumerable<BookingParticipant>> GetParticipantsForBooking(int bookingId)
    {
        try
        {
            return await _db.BookingParticipants.AsNoTracking()
                .Where(p => p.BookingId == bookingId)
                .ToListAsync();
        }
        catch (Exception e)
        {
            _logger.LogError("[ParticipantRepository] ToListAsync() failed in GetParticipantsForBooking() for the BookingId {BookingId}, error message: {ErrorMessage}", bookingId, e.Message);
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

    //Accepting an invitation: the same row, and the seat it holds, becomes a membership. Takes the tracked row from FindParticipation.
    public async Task MarkJoined(BookingParticipant participation)
    {
        try
        {
            participation.Status = ParticipantStatus.Joined;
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
}
