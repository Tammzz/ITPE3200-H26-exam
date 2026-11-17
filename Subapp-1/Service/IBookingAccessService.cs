namespace RoomBooking.Service;

//Who may open a booking's pages. The student ID comes from ICurrentStudentService, never from a form.
public interface IBookingAccessService
{
    Task<BookingAccessResult> GetAccess(int bookingId, int studentId, DateTime nowUtc);
}
