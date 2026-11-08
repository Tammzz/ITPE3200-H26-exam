using Microsoft.EntityFrameworkCore.Storage;
using RoomBooking.Models;

namespace RoomBooking.DAL;

//Reads and writes BookingParticipants rows. It never decides who may join or whether a seat is free:
//the services decide that with ParticipationRules.
public interface IParticipantRepository
{
    Task<BookingParticipant?> FindParticipation(int bookingId, int studentId);
    Task<IEnumerable<BookingParticipant>> GetParticipantsForBooking(int bookingId);
    Task<IEnumerable<BookingParticipant>> GetInvitationsForStudent(int studentId, string? search = null, DateTime? fromUtc = null, DateTime? toUtc = null); //Every property here is nullable except studentId because a student might enter filter data or not.
    Task<bool> HasJoinedOverlappingBooking(int studentId, DateTime startUtc, DateTime endUtc, DateTime nowUtc);
    Task AddParticipation(BookingParticipant participation);
    Task MarkJoined(BookingParticipant participation);
    Task RemoveParticipation(BookingParticipant participation);
    Task RemoveParticipationsById(IEnumerable<int> participationIds);
    Task<IDbContextTransaction> StartTransaction();
}
