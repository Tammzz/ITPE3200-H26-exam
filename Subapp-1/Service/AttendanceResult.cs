namespace RoomBooking.Service;

public enum AttendanceCheckResult
{
    Success,
    BookingNotFound,
    NotMember,
    AccessDenied,
    BookingClosed,
    TooEarly,
    RoomOccupied,
    AlreadyCheckedIn,
    NoOpenAttendance
}

public enum AttendanceEndResult
{
    Ended,
    AlreadyEnded,
    BookingNotFound,
    AccessDenied,
    BookingClosed
}
