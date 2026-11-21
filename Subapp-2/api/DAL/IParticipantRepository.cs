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
    Task<bool> HasJoinedOverlappingBooking(int studentId, int bookingId, DateTime startUtc, DateTime endUtc, DateTime nowUtc);
    Task AddParticipation(BookingParticipant participation);
    Task MarkJoined(BookingParticipant participation, DateTime joinedUtc); // Participant has accepted the invitation or joined a public booking. The service checks that the student may join before calling this.
    Task RemoveParticipation(BookingParticipant participation);
    Task RemoveParticipationsById(IEnumerable<int> participationIds);
    Task<int> RemoveInvitationsForStudent(int studentId);
    Task<int> EndActiveMemberships(int studentId, DateTime nowUtc);
    Task<IDbContextTransaction> StartTransaction();
}
