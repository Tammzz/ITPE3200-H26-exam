namespace RoomBooking.Service;

public interface IAttendanceService
{
    Task<AttendanceResult> TryCheckIn(int bookingId, int studentId, DateTime nowUtc);
    Task<AttendanceResult> TryCheckOut(
        int bookingId, int studentId, int bookingAttendanceId, DateTime nowUtc);
}