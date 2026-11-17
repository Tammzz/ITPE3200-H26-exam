using RoomBooking.DAL;
using RoomBooking.ViewModels;

namespace RoomBooking.Helpers;

// What the My bookings address asks for, after clean-up: the tab and the search term.
public record BookingListState(BookingTab Tab, string? Search);

// The My bookings rules that need no database: reading the address, the count line, the address values
// for links and the empty states.
public static class BookingListBuilder
{
    // Address values. An unknown tab falls back to Upcoming; the search is trimmed and an empty one
    // counts as no search. Old addresses with range or filters still open the list, without them.
    public static BookingListState Read(string? tab, string? search) => new(
        string.Equals(tab, "past", StringComparison.OrdinalIgnoreCase) ? BookingTab.Past : BookingTab.Upcoming,
        string.IsNullOrWhiteSpace(search) ? null : search.Trim());

    // The screen-reader result count: "3 bookings" or "1 booking matches “exam”".
    public static string CountText(int count, string? search)
    {
        var one = count == 1;
        var text = $"{count} {(one ? "booking" : "bookings")}";
        if (search != null) text += $" {(one ? "matches" : "match")} “{search}”";
        return text;
    }

    // The address values for a link to the list. Defaults are left out, so a plain list is just /Bookings.
    public static List<KeyValuePair<string, string>> Fields(BookingListState state)
    {
        var fields = new List<KeyValuePair<string, string>>();
        if (state.Tab == BookingTab.Past) fields.Add(new("tab", "past"));
        if (state.Search != null) fields.Add(new("search", state.Search));
        return fields;
    }

    // The panel shown in place of the cards when the tab lists nothing: the empty state with Book a room, or
    // the search that found nothing with Clear search.
    public static MessagePanelModel EmptyPanel(BookingListState state, string bookRoomHref, string clearSearchHref) =>
        state.Search == null
            ? new(MessagePanelType.EmptyState, "No bookings to show", "Book a room for your group.")
            {
                PrimaryAction = new MessageActionModel("Book a room", bookRoomHref)
            }
            : new(MessagePanelType.EmptyState, $"No bookings match “{state.Search}”", "Check the spelling, or search by booking title or room.")
            {
                PrimaryAction = new MessageActionModel("Clear search", clearSearchHref) { FocusFallbackId = "booking-search" }
            };
}
