namespace RoomBooking.Service;

// Defines the service for ending bookings early, either manually by the organiser or automatically according to the attendance rules.
public interface IEndingService
{
    Task<bool> EnsureActiveInTransaction(int bookingId, DateTime nowUtc);
    Task<EndBookingResult> EndManually(int bookingId, int organiserStudentId, DateTime nowUtc);
    Task EndForInsufficientAttendanceInTransaction(int bookingId, DateTime endedUtc);
    Task ProcessDueReleasesInTransaction(DateTime nowUtc);
    Task ProcessDueReleases(DateTime nowUtc);
}