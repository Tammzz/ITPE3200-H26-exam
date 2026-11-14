namespace RoomBooking.Service;

public interface IAttendanceService
{
    Task<AttendanceCheckResult> TryCheckIn(int bookingId, int studentId, DateTime nowUtc);
    Task<AttendanceCheckResult> TryCheckOut(int bookingId, int studentId, int bookingAttendanceId, DateTime nowUtc);
    Task<AttendanceEndResult> TryEndBooking(int bookingId, int studentId, DateTime nowUtc);
    Task<int> ProcessDueRelease(DateTime nowUtc);
    Task<bool> ProcessDueReleaseInTransaction(int bookingId, DateTime nowUtc);
}
