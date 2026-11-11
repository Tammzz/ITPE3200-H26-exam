namespace RoomBooking.Service;

// Defines what a check-in or check-out attempt returns. The controller turns each value into a page or a message.
public enum AttendanceResult
{
    CheckedIn,
    AlreadyCheckedIn,
    CheckedOut,
    CheckedOutAndEnded,
    BookingNotFound,
    NotMember,
    TooEarly,
    RoomOccupied,
    NoOpenAttendance,
    StaleAttendance,
    BookingEnded
}