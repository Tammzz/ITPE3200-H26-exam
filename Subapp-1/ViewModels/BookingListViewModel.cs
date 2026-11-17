using RoomBooking.DAL;

namespace RoomBooking.ViewModels;

// Model for the _BookingTabs partial: the active tab and the address of each tab.
public record BookingTabsModel(BookingTab Active, string UpcomingHref, string PastHref);

// Model for Bookings/Index (My bookings). Built by BookingsController from the cleaned address values;
// the view only prints it. Every address here keeps the parts of the list state it should keep.
public class BookingListViewModel
{
    public required BookingTab Tab { get; init; }

    // The trimmed search term, or null without a search.
    public string? Search { get; init; }

    // The tab's bookings as cards: Upcoming soonest first, Past latest first.
    public required List<BookingCardModel> Items { get; init; }

    // The result count for screen readers ("3 bookings", "1 booking matches “exam”"). Not shown visually.
    public required string CountText { get; init; }

    public required BookingTabsModel Tabs { get; init; }

    // The same list without the search (keeps the tab).
    public required string ClearSearchHref { get; init; }

    // Shown in place of the cards when the tab lists nothing.
    public MessagePanelModel? Empty { get; init; }
}
