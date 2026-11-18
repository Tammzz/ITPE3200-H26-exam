using RoomBooking.Helpers;

namespace RoomBooking.ViewModels;

// Model for the _BookingTabs partial: the active tab and the address of each tab.
public record BookingTabsModel(BookingListTab Active, string UpcomingHref, string PastHref, string InvitationsHref);

// Model for Bookings/Index (My bookings). Built by BookingsController from the cleaned address values;
// the view only prints it. Every address here keeps the parts of the list state it should keep.
public class BookingListViewModel
{
    public required BookingListTab Tab { get; init; }

    // The trimmed search term, or null without a search.
    public string? Search { get; init; }

    // The tab's bookings as cards: Upcoming soonest first, Past latest first. Empty on the Invitations tab.
    public required List<BookingCardModel> Items { get; init; }

    // The Invitations tab: the invitations the student can still answer, soonest first.
    public List<InvitationCardModel> Invitations { get; init; } = [];

    // "Decline invitation?" over the Invitations tab (decline={bookingId} in the address), and where Keep invitation goes.
    public MessagePanelModel? Dialog { get; init; }
    public string? CloseHref { get; init; }

    // The result count for screen readers ("3 bookings", "1 booking matches “exam”"). Not shown visually.
    public required string CountText { get; init; }

    public required BookingTabsModel Tabs { get; init; }

    // The same list without the search (keeps the tab).
    public required string ClearSearchHref { get; init; }

    // Shown in place of the cards when the tab lists nothing.
    public MessagePanelModel? Empty { get; init; }
}
