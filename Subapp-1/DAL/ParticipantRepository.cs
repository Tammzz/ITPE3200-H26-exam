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
}
