namespace RoomBooking.Service;

//Booking chat (spec 06). Every method takes the signed-in student's ID and the server time, never values from a form.
public interface IMessageService
{
    Task<BookingChat> GetChat(int bookingId, int studentId, DateTime nowUtc);
}
