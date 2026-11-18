using RoomBooking.DAL;
using RoomBooking.ViewModels;

namespace RoomBooking.Helpers;

// The My bookings tabs. Upcoming and Past list bookings (the repository's BookingTab); Invitations lists the
// invitations the student can still answer.
public enum BookingListTab
{
    Upcoming,
    Past,
    Invitations
}

// What the My bookings address asks for, after clean-up: the tab and the search term.
public record BookingListState(BookingListTab Tab, string? Search)
{
    // The repository's tab for Upcoming and Past.
    public BookingTab BookingTab => Tab == BookingListTab.Past ? BookingTab.Past : BookingTab.Upcoming;
}

// The My bookings rules that need no database: reading the address, the count line, the address values
// for links and the empty states.
public static class BookingListBuilder
{
    // Address values. An unknown tab falls back to Upcoming; the search is trimmed and an empty one
    // counts as no search. Old addresses with range or filters still open the list, without them.
    public static BookingListState Read(string? tab, string? search) => new(
        tab?.ToLowerInvariant() switch
        {
            "past" => BookingListTab.Past,
            "invitations" => BookingListTab.Invitations,
            _ => BookingListTab.Upcoming
        },
        string.IsNullOrWhiteSpace(search) ? null : search.Trim());

    // The screen-reader result count: "3 bookings" or "1 booking matches “exam”" ("2 invitations" on the Invitations tab).
    public static string CountText(int count, string? search, string singular = "booking", string plural = "bookings")
    {
        var one = count == 1;
        var text = $"{count} {(one ? singular : plural)}";
        if (search != null) text += $" {(one ? "matches" : "match")} “{search}”";
        return text;
    }

    // The address values for a link to the list. Defaults are left out, so a plain list is just /Bookings.
    public static List<KeyValuePair<string, string>> Fields(BookingListState state)
    {
        var fields = new List<KeyValuePair<string, string>>();
        if (state.Tab == BookingListTab.Past) fields.Add(new("tab", "past"));
        if (state.Tab == BookingListTab.Invitations) fields.Add(new("tab", "invitations"));
        if (state.Search != null) fields.Add(new("search", state.Search));
        return fields;
    }

    // The panel shown in place of the cards when the tab lists nothing: the empty state with Book a room, or
    // the search that found nothing with Clear search. The Invitations tab has its own empty state, with no action
    // (Figma Join a room / invitations-empty).
    public static MessagePanelModel EmptyPanel(BookingListState state, string bookRoomHref, string clearSearchHref) =>
        state.Search != null
            ? new(MessagePanelType.EmptyState,
                state.Tab == BookingListTab.Invitations ? $"No invitations match “{state.Search}”" : $"No bookings match “{state.Search}”",
                "Check the spelling, or search by booking title or room.")
            {
                PrimaryAction = new MessageActionModel("Clear search", clearSearchHref) { FocusFallbackId = "booking-search" }
            }
            : state.Tab == BookingListTab.Invitations
                ? new(MessagePanelType.EmptyState, "No invitations", "When someone invites you to a booking, it appears here.")
                : new(MessagePanelType.EmptyState, "No bookings to show", "Book a room for your group.")
                {
                    PrimaryAction = new MessageActionModel("Book a room", bookRoomHref)
                };
}
