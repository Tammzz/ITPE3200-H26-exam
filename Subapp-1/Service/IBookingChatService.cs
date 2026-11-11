using RoomBooking.Models;

namespace RoomBooking.Service;

public interface IBookingChatService
{
    Task<BookingChatReadResult> GetMessages(int bookingId, int studentId, DateTime nowUtc);
    Task<BookingChatResult> TrySendMessage(int bookingId, int studentId, string content, DateTime nowUtc);
}
