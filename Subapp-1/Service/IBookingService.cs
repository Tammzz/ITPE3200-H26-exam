namespace RoomBooking.Service;
using RoomBooking.DAL;
using RoomBooking.Models;

public interface IBookingService
{
    Task<ResultsFromBooking> TryCreateBooking(Booking booking, DateTime nowUtc, IReadOnlyList<string>? inviteeEmails = null);
    Task<IReadOnlyDictionary<int, InviteeProblem>> CheckInvitees(int organiserStudentId, IReadOnlyList<string> inviteeEmails);
    Task<bool> IsOrganiserBusy(int organiserStudentId, DateTime startUtc, DateTime endUtc, DateTime nowUtc);
    Task<ResultsFromBooking> TryUpdateBooking(Booking booking, DateTime nowUtc);
    Task<ResultsFromCancellation> TryCancelBooking(int bookingId, int studentId, DateTime nowUtc);

}