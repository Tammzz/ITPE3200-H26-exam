using Microsoft.EntityFrameworkCore.Storage;
using RoomBooking.Models;

namespace RoomBooking.DAL;

public interface IBookingRepository
{
    Task<IEnumerable<Booking>> GetAll();
    Task<IEnumerable<Booking>> GetBookings(BookingListQuery query);
    Task<IEnumerable<Booking>> SearchPublicActivities(ActivitySearch search, DateTime nowUtc);
    Task<IDbContextTransaction> StartTransaction();
    Task<Booking?> FindBookingById(int id);
    Task<Booking?> FindBookingWithOrganiser(int id);
    Task Create(Booking booking);
    Task Update(Booking booking);
    Task<bool> SetEarlyEndedUtc(int bookingId, DateTime endedUtc);
    Task<IReadOnlyList<int>> GetBookingIdsDueForRelease(DateTime nowUtc);
    Task<bool> IsRoomInUseByAnotherBooking(int roomId, int bookingId, DateTime nowUtc);
    Task<bool> ChangeOrganiser(int bookingId, int organiserStudentId);
    Task<bool> OrganisesUnfinishedBooking(int studentId, DateTime nowUtc);
    Task<bool> Delete(int id);
}