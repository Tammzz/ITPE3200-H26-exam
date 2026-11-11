using RoomBooking.Models;

namespace RoomBooking.Service;

//Invitations and joining (spec 05). Every method takes the signed-in student's ID and the server time,
//never values from a form.
public interface IParticipationService
{
    Task<IEnumerable<BookingParticipant>> GetActiveInvitations(int studentId, DateTime nowUtc, string? search = null, DateTime? fromUtc = null, DateTime? toUtc = null);
    Task<ResultsFromParticipation> TryJoinOrRejoin(int bookingId, int studentId, DateTime nowUtc);
    Task<ResultsFromParticipation> TryInviteStudent(int bookingId, int organiserStudentId, string email, DateTime nowUtc);
    Task<ResultsFromParticipation> TryAcceptInvitation(int bookingId, int studentId, DateTime nowUtc);
    Task<ResultsFromParticipation> TryDeclineInvitation(int bookingId, int studentId, DateTime nowUtc);
}
