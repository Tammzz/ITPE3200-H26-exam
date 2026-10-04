using System.Globalization;

namespace RoomBooking.Helpers;

// The times a booking can use, in campus time: 30-minute steps inside the university hours, 08:00 to 22:00
// (spec 03, decision 4). Shared by Book a room now and by the room page and booking forms later.
public static class BookingTimeOptions
{
    public static readonly TimeOnly Opening = new(8, 0);
    public static readonly TimeOnly Closing = new(22, 0);

    private const int StepMinutes = 30;
    private const int DefaultLengthMinutes = 120;

    // Start 08:00–21:30 and End 08:30–22:00, so the shortest booking is one step.
    public static readonly IReadOnlyList<TimeOnly> StartTimes = Steps(Opening, Closing.AddMinutes(-StepMinutes));
    public static readonly IReadOnlyList<TimeOnly> EndTimes = Steps(Opening.AddMinutes(StepMinutes), Closing);

    // The hour marks of a room timeline: every full hour from 08:00 to 22:00.
    public static readonly IReadOnlyList<TimeOnly> HourMarks =
        Enumerable.Range(Opening.Hour, Closing.Hour - Opening.Hour + 1).Select(hour => new TimeOnly(hour, 0)).ToList();

    // The first two hours of a day: the default on a later day, and for a visit after the last start time.
    public static readonly (TimeOnly Start, TimeOnly End) FirstSlot = (Opening, Opening.AddMinutes(DefaultLengthMinutes));

    // How a time or date is written in the query string and in option values. InvariantCulture keeps
    // the text the same on every machine, which the model binder also expects.
    public static string Value(TimeOnly time) => time.ToString("HH:mm", CultureInfo.InvariantCulture);
    public static string Value(DateOnly date) => date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);

    // The time a first visit starts with: the next half hour after now, two hours long.
    // Before 08:00 it is 08:00–10:00 today. A start late in the evening ends at 22:00 (20:30 gives 20:30–22:00).
    // When no start time is left today (from 21:30) it is 08:00–10:00 tomorrow.
    // "Now" is a parameter so the rule can be tested at any time of day.
    public static (DateOnly Date, TimeOnly Start, TimeOnly End) DefaultSelection(DateTime campusNow)
    {
        var today = DateOnly.FromDateTime(campusNow);
        var opening = MinutesIntoDay(Opening);
        var closing = MinutesIntoDay(Closing);

        // Rounded down to the half hour, plus one step, so the start is always later than now.
        // Minutes are used instead of TimeOnly because TimeOnly wraps around at midnight.
        var nextHalfHour = MinutesIntoDay(TimeOnly.FromDateTime(campusNow)) / StepMinutes * StepMinutes + StepMinutes;

        if (nextHalfHour > closing - StepMinutes)
        {
            return (today.AddDays(1), FirstSlot.Start, FirstSlot.End);
        }

        var start = Math.Max(nextHalfHour, opening);
        var end = Math.Min(start + DefaultLengthMinutes, closing);
        return (today, TimeOnly.MinValue.AddMinutes(start), TimeOnly.MinValue.AddMinutes(end));
    }

    private static int MinutesIntoDay(TimeOnly time) => time.Hour * 60 + time.Minute;

    private static List<TimeOnly> Steps(TimeOnly first, TimeOnly last)
    {
        var times = new List<TimeOnly>();
        for (var time = first; time <= last; time = time.AddMinutes(StepMinutes))
        {
            times.Add(time);
        }
        return times;
    }
}
