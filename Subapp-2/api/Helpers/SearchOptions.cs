namespace RoomBooking.Helpers;

public static class SearchOptions
{
    // The Date dropdown lists today and the 13 days after it.
    public const int DateOptionDays = 14;

    // The Minimum seats choices ("2 or more" … "12 or more"). The sample rooms have 4, 6, 8 and 10 seats.
    public static readonly IReadOnlyList<int> MinimumSeats = [2, 4, 6, 8, 10, 12];

    /* Join a room's first search: today, from the half hour that is running now until closing time, so a session in
       progress is still found (14:10 gives 14:00–22:00). Never before opening or after the last start time. */
    public static (DateOnly Date, TimeOnly Start, TimeOnly End) ActivityWindow(DateTime campusNow)
    {
        var now = TimeOnly.FromDateTime(campusNow);
        var halfHour = new TimeOnly(now.Hour, now.Minute < 30 ? 0 : 30);
        var lastStart = BookingTimeOptions.StartTimes[^1];
        var start = halfHour < BookingTimeOptions.Opening ? BookingTimeOptions.Opening
            : halfHour > lastStart ? lastStart
            : halfHour;
        return (DateOnly.FromDateTime(campusNow), start, BookingTimeOptions.Closing);
    }
}
