using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;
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

    // "any" or "week": the applied date range, also the value the Date range dropdown shows.
    [Display(Name = "Date range")]
    public string Range { get; init; } = "any";

    public bool FiltersOpen { get; init; }

    // The tab's bookings as cards: Upcoming soonest first, Past latest first.
    public required List<BookingCardModel> Items { get; init; }

    // The result count for screen readers ("3 bookings", "1 booking matches “exam”"). Not shown visually.
    public required string CountText { get; init; }

    public required BookingTabsModel Tabs { get; init; }
    public required IReadOnlyList<SelectListItem> RangeOptions { get; init; }

    // The filter button: the same list with the panel opened, or closed when it is open.
    public required string FiltersHref { get; init; }

    // The same list without the search (keeps the tab and the range), and without the range
    // (keeps the tab and the search). Both close the panel.
    public required string ClearSearchHref { get; init; }
    public required string ClearFiltersHref { get; init; }

    // Shown in place of the cards when the tab lists nothing.
    public MessagePanelModel? Empty { get; init; }
}
