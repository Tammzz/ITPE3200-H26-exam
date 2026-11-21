namespace RoomBooking.Service;

public enum ResultsFromCancellation
{
    Cancelled, // The booking and its messages, participants and attendance records were deleted together.
    BookingNotFound, // No student booking with this BookingId, also when it was cancelled a moment ago. Campus blocks count as not found.
    AccessDenied, // The student is not the booking's current organiser.
    AlreadyStarted // The scheduled start has been reached. From then on the organiser uses End booking instead.
}
