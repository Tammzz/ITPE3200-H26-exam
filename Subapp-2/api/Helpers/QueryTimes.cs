using System.Globalization;

namespace RoomBooking.Helpers;

/* The date and times that Book a room, the room page and Join a room send in the address, read and checked with
   Subapp 1's rules and messages. Kept in one place so the room and activity endpoints answer the same way. */
public static class QueryTimes
{
    // A request's date and times, each read with the two methods below.
    public static (DateOnly? Date, TimeOnly? Start, TimeOnly? End) Parse(string? date, string? start, string? end) =>
        (ParseDate(date), ParseTime(start), ParseTime(end));

    /* Subapp 1's date and time rules for looking at rooms and activities: the booking rules, except that a start that
       has already passed today isn't refused (the availability check and saving refuse it, and Join a room's first
       search starts at the half hour that is running). With checkTimes false, for the room page without times, only
       the date is checked. */
    public static Dictionary<string, string> BrowsingErrors(DateOnly? date, TimeOnly? start, TimeOnly? end,
        DateTime campusNow, bool checkTimes = true) =>
        BookingTimeValidator.Validate(date, start, end, campusNow)
            .Where(error => error.Rule != BookingTimeRule.StartPassed && (checkTimes || error.Field == BookingTimeField.Date))
            .ToDictionary(error => error.Field.ToString(), error => error.Message);

    // The chosen campus times in UTC, to compare with the stored bookings. Null only inside a clock change at night,
    // which the 08:00–22:00 lists never reach.
    public static (DateTime StartUtc, DateTime EndUtc)? ToUtc(DateOnly day, TimeOnly start, TimeOnly end) =>
        CampusTimeConversion.TryConvertToUtc(day.ToDateTime(start), out var startUtc)
        && CampusTimeConversion.TryConvertToUtc(day.ToDateTime(end), out var endUtc)
            ? (startUtc, endUtc)
            : null;

    /* A campus date written yyyy-MM-dd and a time written HH:mm. Anything else counts as missing, so it gets the
       same message as in Subapp 1: "Choose a date." or "Choose a start time.". */
    private static DateOnly? ParseDate(string? text) =>
        DateOnly.TryParseExact(text, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var date) ? date : null;

    private static TimeOnly? ParseTime(string? text) =>
        TimeOnly.TryParseExact(text, "HH:mm", CultureInfo.InvariantCulture, DateTimeStyles.None, out var time) ? time : null;
}
