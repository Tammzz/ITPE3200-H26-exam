using RoomBooking.Models;

namespace RoomBooking.DAL;

public interface IBookingRepository
{
    Task<IEnumerable<Booking>> GetAll();
    Task<IEnumerable<Booking>> GetBookings(BookingListQuery query);
    Task<bool> BookingHasOverlap(int roomId, int? bookingId, DateTime startUtc, DateTime endUtc);
    Task<Booking?> FindBookingById(int id);
    Task<ResultsFromBooking> Create(Booking booking);
    Task<ResultsFromBooking> Update(Booking booking);
    Task<bool> Delete(int id);
}