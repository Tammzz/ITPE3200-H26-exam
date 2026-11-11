using RoomBooking.Models;

namespace RoomBooking.Service;

public enum BookingChatResult
{
    Success,
    BookingNotFound,
    AccessDenied,
    BookingClosed,
    ReadOnly,
    InvalidMessage
}

public record BookingChatReadResult(BookingChatResult Result, IReadOnlyList<Message> Messages);
