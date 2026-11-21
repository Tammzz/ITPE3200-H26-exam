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
    BookingClosed,
    NotStarted //Before the start the organiser cancels instead (spec 04).
}
