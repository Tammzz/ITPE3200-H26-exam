using RoomBooking.Models;

namespace RoomBooking.DAL;

public interface IBookingRepository
{
    Task<IEnumerable<Booking>?> GetAll();
    Task<bool> BookingHasOverlap(int roomId, int? bookingId, DateTime startUtc, DateTime endUtc);
    Task<Booking?> FindBookingById(int id);
    Task<bool> CreateBooking(Booking booking);
    Task<bool> Update(Booking booking);
    Task<bool> Delete(int id);
}