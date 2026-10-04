namespace RoomBooking.Helpers;

// The date and time rules for a booking, kept in one place so Book a room, the room page and the booking
// forms give the same messages (spec 03, Copy and validation).
// Build step 4 starts it with the end-after-start rule; the other rules (past date, university hours,
// a start that has passed, clock changes) arrive with the room page and the booking form.
public static class BookingTimeValidator
{
    // The message for the End field when the end is not after the start, or null when the range is fine.
    public static string? EndAfterStartError(TimeOnly start, TimeOnly end) =>
        end > start ? null : $"Choose an end time after {BookingTimeOptions.Value(start)}.";
}
