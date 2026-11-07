namespace RoomBooking.Service;

//Invitations and joining (spec 05). Every method takes the signed-in student's ID and the server time,
//never values from a form.
public interface IParticipationService
{
    Task<ResultsFromParticipation> TryInviteStudent(int bookingId, int organiserStudentId, string email, DateTime nowUtc);
    Task<ResultsFromParticipation> TryAcceptInvitation(int bookingId, int studentId, DateTime nowUtc);
    Task<ResultsFromParticipation> TryDeclineInvitation(int bookingId, int studentId, DateTime nowUtc);
}
