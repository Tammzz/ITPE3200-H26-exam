namespace RoomBooking.ViewModels;

// One day in the month calendar. Label is the full date for screen readers ("Thursday 1 October 2026").
// Href opens Book a room on that day; it is null for a day that has passed, which is shown disabled.
public record CalendarDayModel(int Day, string Label, string? Href, bool IsSelected);

// Model for the _MonthCalendar partial (Figma Calendar / Month): one month, Monday first.
// Weeks holds seven cells per week; a null cell is a blank before the 1st or after the last day.
// PreviousHref is null on the current month, because earlier months have no day that can be chosen.
public record MonthCalendarModel(
    string Title, // "October 2026"
    string? PreviousHref,
    string NextHref,
    IReadOnlyList<IReadOnlyList<CalendarDayModel?>> Weeks);
