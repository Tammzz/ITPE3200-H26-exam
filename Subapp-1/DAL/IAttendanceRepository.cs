using RoomBooking.Models;

namespace RoomBooking.DAL;

//Reads and writes BookingAttendances rows, one attendance record per check-in. It never decides who may check in or when a booking ends:
//the attendance service decides that. Every repository shares the request's DbContext, so
//IParticipantRepository.StartTransaction also covers the writes made here.
public interface IAttendanceRepository
{
    Task<BookingAttendance?> FindOpenAttendance(int participantId);
    Task<IEnumerable<BookingAttendance>> GetAttendanceForBooking(int bookingId);
    Task<bool> IsRoomOccupied(int roomId, DateTime nowUtc, int? exceptBookingId = null);
    Task<bool> IsStudentCheckedIn(int studentId, DateTime nowUtc);
    Task<BookingAttendance> StartAttendance(int participantId, DateTime checkedInUtc);
    Task<bool> CheckOutMember(BookingParticipant participation, int bookingAttendanceId, DateTime checkedOutUtc);
    Task<int> CloseOpenAttendanceForBooking(int bookingId, DateTime checkedOutUtc);
}
