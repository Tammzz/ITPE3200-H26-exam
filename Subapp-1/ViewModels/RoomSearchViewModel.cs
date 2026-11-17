using Microsoft.AspNetCore.Mvc.Rendering;

namespace RoomBooking.ViewModels;

// Model for Rooms/Index (Book a room). Built by RoomsController; the view only prints it.
// One model serves both layouts: the mobile and tablet list and the desktop sidebar, toolbar and room columns.
public class RoomSearchViewModel
{
    // The search as the page used it: date, start and end are always set here.
    public required RoomSearchInput Input { get; init; }

    // Options for the Date, Start and End dropdowns. The values are "yyyy-MM-dd" and "HH:mm".
    public required IReadOnlyList<SelectListItem> DateOptions { get; init; }
    public required IReadOnlyList<SelectListItem> StartOptions { get; init; }
    public required IReadOnlyList<SelectListItem> EndOptions { get; init; }

    // The filter controls (the desktop sidebar; hidden on mobile and tablet, where they still travel with the form).
    public required RoomFiltersModel Filters { get; init; }

    // Desktop date navigation: the month calendar, and the day stepper with Today.
    public required MonthCalendarModel Calendar { get; init; }
    public required DateStepperModel Stepper { get; init; }

    // False when End is not after Start. The page then shows the field message and no results.
    public bool HasValidTime { get; init; }

    // The parts of the search the form has no control for (the selected room, the booking being changed and
    // the calendar's month), as hidden fields, so a new search keeps them.
    public IReadOnlyList<KeyValuePair<string, string?>> CarriedFields { get; init; } = [];

    // The rooms that pass the filters, in name order, each marked free or taken at the chosen time.
    public IReadOnlyList<RoomTimelineModel> Rooms { get; init; } = [];

    // The mobile and tablet list: free rooms only.
    public IEnumerable<RoomTimelineModel> FreeRooms => Rooms.Where(room => room.IsFreeAtSelection);

    // The desktop room columns on this page: every room that passes the filters, or only the free ones with Vacant only.
    public IReadOnlyList<RoomTimelineModel> DesktopRooms { get; init; } = [];

    // Previous and next page of room columns. Null when there are no columns to page through.
    public RoomPagerModel? Pager { get; init; }

    // The desktop selection bar. Null until a room is selected, so a first visit has no bar.
    public SelectionModel? Selection { get; init; }

    public int TotalRooms { get; init; } // Every room, before the filters.
    public int MatchCount { get; init; } // Rooms that pass the filters.
    public int FreeCount { get; init; } // Of those, the rooms that are free at the chosen time.

    // The screen-reader count "n of 5 rooms match your filters." describes what each layout lists:
    // free rooms on mobile and tablet (FreeCount); on desktop the matching rooms, or the free ones with Vacant only.
    public int DesktopCount => Input.VacantOnly ? FreeCount : MatchCount;

    // Chosen filters, for "Filters (n)" and for showing the result count: campus, building, floor and
    // minimum seats count one each, and every equipment item counts one.
    public int ActiveFilterCount { get; init; }

    // The filters leave no room at all (the no-match state on every layout).
    public bool NoMatch => ActiveFilterCount > 0 && MatchCount == 0;

    // Book a room with the same date and times but no filters.
    public required string ClearFiltersHref { get; init; }

    // "Step 1 of 3" above the title for a signed-in student starting a booking. Guests and a room change
    // for an existing booking have no step counter.
    public string? StepText { get; init; }

    // Back to the booking form the student came from to change the room, with what was typed there:
    // Add booking details, or the edit form of the booking being changed. Null on an ordinary visit.
    public string? CancelHref { get; init; }
}
