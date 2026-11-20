using RoomBooking.Models;
using RoomBooking.DAL;

namespace RoomBooking.Service;

//Invitations and joining (spec 05). Every method takes the signed-in student's ID and the server time,
//never values from a form.
public interface IParticipationService
{
    Task<IEnumerable<BookingParticipant>> GetActiveInvitations(int studentId, DateTime nowUtc, string? search = null, DateTime? fromUtc = null, DateTime? toUtc = null);
    Task<ResultsFromParticipation> TryInviteStudent(int bookingId, int organiserStudentId, string email, DateTime nowUtc);
    Task<IReadOnlyList<StudentSuggestion>> SuggestInvitees(int studentId, int? bookingId, string? text, IReadOnlyCollection<string> addedEmails, DateTime nowUtc);
    Task<ResultsFromParticipation> TryAcceptInvitation(int bookingId, int studentId, DateTime nowUtc);
    Task<ResultsFromParticipation> TryDeclineInvitation(int bookingId, int studentId, DateTime nowUtc);
    Task<ResultsFromParticipation> TryJoinBooking(int bookingId, int studentId, DateTime nowUtc);
}
