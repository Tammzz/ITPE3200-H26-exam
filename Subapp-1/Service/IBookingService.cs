namespace RoomBooking.Service;
using RoomBooking.DAL;
using RoomBooking.Models;

public interface IBookingService
{
    Task<ResultsFromBooking> TryCreateBooking(Booking booking);
    Task<ResultsFromBooking> TryUpdateBooking(Booking booking, DateTime nowUtc);
    
}