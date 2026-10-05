namespace RoomBooking.Helpers;

// The field a date or time error belongs to. The name is also the field's ModelState key (with the form's prefix).
public enum BookingTimeField
{
    Date,
    Start,
    End
}

// The rule a date or time broke. The banner depends on it: one rule has its own sentence, different rules
// together get the general one. The booking form also uses it to build its banners that mention the title.
public enum BookingTimeRule
{
    Missing,
    PastDate,
    OutsideHours,
    EndNotAfterStart,
    StartPassed
}

// One date or time error: the field it shows under, the rule it broke and the message for the field.
public record BookingTimeError(BookingTimeField Field, BookingTimeRule Rule, string Message);

// The date and time rules for a booking, kept in one place so Book a room, the room page and the booking
// forms give the same messages (spec 03, Copy and validation).
// Book a room only checks that the end is after the start. The room page's Continue to booking runs every
// rule through Validate, and so do the booking POST actions Review and Create. Edit goes through ValidateEdit,
// which runs the same rules and leaves an unchanged date or start out of the rules about the past.
// Whether the room is free is not a rule here: it needs the room's bookings, which the caller has.
// The clock-change rule is not here either: a time inside 08:00–22:00 always exists in campus time.
public static class BookingTimeValidator
{
    // The banner when the date and times are fine but the room is taken at that time. It sits here so the
    // room page and the booking form's clash state use the same sentence.
    public const string RoomUnavailable = "This room is unavailable for your selected time. Choose another time or room.";

    // The banner when Save changes on Edit booking finds the room taken at the new time. Nothing was saved,
    // so the booking keeps its old room and time.
    public const string EditConflict = "Your changes were not saved because this time is unavailable; choose another time.";

    // The message for the End field when the end is not after the start, or null when the range is fine.
    public static string? EndAfterStartError(TimeOnly start, TimeOnly end) =>
        end > start ? null : $"Choose an end time after {BookingTimeOptions.Value(start)}.";

    // Checks a date, start and end in campus time and returns the errors in field order (Date, Start, End).
    // An empty list means the values can be booked as far as the date and time rules go.
    // "Now" is a parameter so the rules can be tested at any time of day.
    public static List<BookingTimeError> Validate(DateOnly? date, TimeOnly? start, TimeOnly? end, DateTime campusNow)
    {
        var errors = new List<BookingTimeError>();
        var today = DateOnly.FromDateTime(campusNow);

        // A date too far ahead to work with counts as unreadable, so it is missing like any other bad date.
        date = BookingTimeOptions.Readable(date);

        // Date: required, and today or later.
        if (date == null)
        {
            errors.Add(new(BookingTimeField.Date, BookingTimeRule.Missing, "Choose a date."));
        }
        else if (date < today)
        {
            errors.Add(new(BookingTimeField.Date, BookingTimeRule.PastDate, "Choose today or a future date."));
        }

        // Start and end, each on its own: inside the university hours and on the field's 30-minute list.
        var startError = TimeError(BookingTimeField.Start, start, BookingTimeOptions.StartTimes, "Choose a start time.");
        var endError = TimeError(BookingTimeField.End, end, BookingTimeOptions.EndTimes, "Choose an end time.");

        // The range is only judged when both times are usable, so a field never gets two messages.
        if (startError == null && endError == null && EndAfterStartError(start!.Value, end!.Value) is string rangeMessage)
        {
            endError = new(BookingTimeField.End, BookingTimeRule.EndNotAfterStart, rangeMessage);
        }

        // A start that has passed is only judged today, and only when the start itself is usable.
        // It comes after the range check, because a passed start still tells whether the end is after it.
        if (startError == null && date == today && start <= TimeOnly.FromDateTime(campusNow))
        {
            startError = new(BookingTimeField.Start, BookingTimeRule.StartPassed, "Choose a start time later than now.");
        }

        if (startError != null) errors.Add(startError);
        if (endError != null) errors.Add(endError);
        return errors;
    }

    // Edit booking: the same rules, except that a rule about the past only judges a value the student changed.
    // A booking that has started, or an older one, would otherwise fail on a date or start it already had,
    // even when only the title was edited.
    // - The past-date rule applies only when the date differs from the saved one.
    // - The start-passed rule applies only when the date or the start differs from the saved ones.
    // savedCampusStart is the booking's saved start in campus time.
    public static List<BookingTimeError> ValidateEdit(DateOnly? date, TimeOnly? start, TimeOnly? end, DateTime campusNow, DateTime savedCampusStart)
    {
        var dateChanged = date != DateOnly.FromDateTime(savedCampusStart);
        var startChanged = start != TimeOnly.FromDateTime(savedCampusStart);

        return Validate(date, start, end, campusNow)
            .Where(error => error.Rule switch
            {
                BookingTimeRule.PastDate => dateChanged,
                BookingTimeRule.StartPassed => dateChanged || startChanged,
                _ => true
            })
            .ToList();
    }

    // The banner for a list of date and time errors, or null when there are none.
    // One rule gives its own sentence; errors from different rules give the general one.
    public static string? Banner(IReadOnlyList<BookingTimeError> errors)
    {
        if (errors.Count == 0)
        {
            return null;
        }

        var rules = errors.Select(error => error.Rule).Distinct().ToList();
        var messages = errors.Select(error => error.Message).Distinct().ToList();
        if (rules.Count > 1)
        {
            return "Check the highlighted fields.";
        }

        return rules[0] switch
        {
            BookingTimeRule.PastDate => "The selected date is in the past.",
            BookingTimeRule.EndNotAfterStart => "The end time must be later than the start time.",
            // The other rules use the field message as the banner. Several fields with different messages
            // (a missing date and start, for example) get the general sentence.
            _ => messages.Count == 1 ? messages[0] : "Check the highlighted fields."
        };
    }

    // One time on its own. Outside 08:00–22:00 has its own message. A time inside the hours that is not on
    // the field's list (14:15, or a start of 22:00) counts as missing, like a value that is not there at all.
    private static BookingTimeError? TimeError(BookingTimeField field, TimeOnly? time, IReadOnlyList<TimeOnly> allowed, string missingMessage)
    {
        if (time is not TimeOnly given)
        {
            return new(field, BookingTimeRule.Missing, missingMessage);
        }
        if (!BookingTimeOptions.IsInsideHours(given))
        {
            return new(field, BookingTimeRule.OutsideHours, "Choose a time between 08:00 and 22:00.");
        }
        return allowed.Contains(given) ? null : new(field, BookingTimeRule.Missing, missingMessage);
    }
}
