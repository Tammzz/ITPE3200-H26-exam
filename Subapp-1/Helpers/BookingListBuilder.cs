using System.Globalization;
using RoomBooking.DAL;
using RoomBooking.ViewModels;

namespace RoomBooking.Helpers;

// What the My bookings address asks for, after clean-up: the tab, the search term, whether the list is
// limited to this week, and whether the filter panel is open.
public record BookingListState(BookingTab Tab, string? Search, bool ThisWeek, bool FiltersOpen)
{
    // The range as the address and the Date range dropdown spell it.
    public string Range => ThisWeek ? BookingListBuilder.WeekRange : BookingListBuilder.AnyRange;
}

// One campus week, Monday to Sunday. FromUtc is Monday 00:00 campus time and ToUtc the next Monday 00:00
// (exclusive), both in UTC, ready for BookingListQuery.
public record BookingWeek(DateOnly Monday, DateOnly Sunday, DateTime FromUtc, DateTime ToUtc)
{
    // "28 Sep – 4 Oct", with the same English month names on every machine.
    public string Label =>
        Monday.ToString("d MMM", CultureInfo.InvariantCulture) + " – " + Sunday.ToString("d MMM", CultureInfo.InvariantCulture);
}

// The My bookings rules that need no database: reading the address, the week's bounds, the count line,
// the address values for links and the empty states. "Today" is a parameter, so the rules can be tested.
public static class BookingListBuilder
{
    public const string AnyRange = "any";
    public const string WeekRange = "week";

    // Address values. An unknown tab or range falls back to the default (Upcoming, Any time);
    // the search is trimmed and an empty one counts as no search.
    public static BookingListState Read(string? tab, string? search, string? range, string? filters) => new(
        string.Equals(tab, "past", StringComparison.OrdinalIgnoreCase) ? BookingTab.Past : BookingTab.Upcoming,
        string.IsNullOrWhiteSpace(search) ? null : search.Trim(),
        string.Equals(range, WeekRange, StringComparison.OrdinalIgnoreCase),
        string.Equals(filters, "open", StringComparison.OrdinalIgnoreCase));

    // The week that holds the campus date. Midnight always exists in campus time (the clocks change at
    // 02:00 and 03:00), so both bounds convert; a clock-change week is 167 or 169 hours long.
    public static BookingWeek Week(DateOnly campusToday)
    {
        var monday = campusToday.AddDays(-(((int)campusToday.DayOfWeek + 6) % 7));
        var sunday = monday.AddDays(6);
        return new BookingWeek(monday, sunday,
            CampusTimeConversion.CampusDayTimelineRange(monday).StartTimeUtc,
            CampusTimeConversion.CampusDayTimelineRange(sunday).EndTimeUtc);
    }

    // The screen-reader result count: "3 bookings", "1 booking matches “exam”",
    // "2 bookings this week (28 Sep – 4 Oct)", or the search and the week together.
    public static string CountText(int count, string? search, BookingWeek? week)
    {
        var one = count == 1;
        var text = $"{count} {(one ? "booking" : "bookings")}";
        if (search != null) text += $" {(one ? "matches" : "match")} “{search}”";
        if (week != null) text += $" this week ({week.Label})";
        return text;
    }

    // The address values for a link to the list. Defaults are left out, so a plain list is just /Bookings.
    public static List<KeyValuePair<string, string>> Fields(BookingListState state)
    {
        var fields = new List<KeyValuePair<string, string>>();
        if (state.Tab == BookingTab.Past) fields.Add(new("tab", "past"));
        if (state.Search != null) fields.Add(new("search", state.Search));
        if (state.ThisWeek) fields.Add(new("range", WeekRange));
        if (state.FiltersOpen) fields.Add(new("filters", "open"));
        return fields;
    }

    // The panel shown in place of the cards when the tab lists nothing. Without a search or filter it is
    // the screen 10 empty state; otherwise it says what found nothing and offers to clear it.
    public static MessagePanelModel EmptyPanel(BookingListState state, string bookRoomHref, string clearSearchHref, string clearFiltersHref)
    {
        var clearSearch = new MessageActionModel("Clear search", clearSearchHref) { FocusFallbackId = "booking-search" };
        var clearFilters = new MessageActionModel("Clear filters", clearFiltersHref) { FocusFallbackId = "booking-filter-toggle" };

        return (state.Search, state.ThisWeek) switch
        {
            (null, false) => new(MessagePanelType.EmptyState, "No bookings to show", "Book a room for your group.")
            {
                PrimaryAction = new MessageActionModel("Book a room", bookRoomHref)
            },
            (null, true) => new(MessagePanelType.EmptyState, "No bookings match your filters", "Try another date range.")
            {
                PrimaryAction = clearFilters
            },
            (_, false) => new(MessagePanelType.EmptyState, $"No bookings match “{state.Search}”", "Check the spelling, or search by booking title or room.")
            {
                PrimaryAction = clearSearch
            },
            _ => new(MessagePanelType.EmptyState, "No bookings match your search and filters", "Try another search or date range.")
            {
                PrimaryAction = clearSearch,
                SecondaryAction = clearFilters
            }
        };
    }
}
