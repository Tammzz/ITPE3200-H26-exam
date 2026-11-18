using Microsoft.AspNetCore.Mvc.Rendering;

namespace RoomBooking.ViewModels;

// Model for the _RoomFilters partial, the Rooms/Filters page (Filter rooms) and the Activities/Filters page
// (Filter activities), mobile and tablet. Built by RoomsController or ActivitiesController; the filter values in
// Input have already been checked against the rooms.
public class RoomFiltersModel
{
    public required RoomFilterInput Input { get; init; }

    // Dropdown options, each starting with its "Choose …" option. Building lists the chosen campus's buildings
    // and Floor the chosen building's floors; without a parent they hold only the "Choose …" option.
    public required IReadOnlyList<SelectListItem> CampusOptions { get; init; }
    public required IReadOnlyList<SelectListItem> BuildingOptions { get; init; }
    public required IReadOnlyList<SelectListItem> FloorOptions { get; init; }
    public required IReadOnlyList<SelectListItem> MinSeatsOptions { get; init; }

    // A child dropdown stays disabled until its parent is chosen.
    public bool BuildingDisabled => Input.Campus == null;
    public bool FloorDisabled => Input.Building == null;

    /* Join a room only: the same search as Input, for the Activity programme and Activity course dropdowns after
       Minimum seats. Null on Book a room, which has no activity labels. The course options are grouped under their
       programme, so site.js can narrow them to the chosen programme. */
    public ActivitySearchInput? Activity { get; set; }
    public IReadOnlyList<SelectListItem> ProgrammeOptions { get; set; } = [];
    public IReadOnlyList<SelectListItem> CourseOptions { get; set; } = [];

    // The submit button and the Clear filters link. The desktop Join a room sidebar names the button
    // Find activities and puts Clear filters above it, as in Figma.
    public string ApplyLabel { get; set; } = "Apply filters";
    public string ApplyId { get; set; } = "room-apply-filters";
    public string ClearId { get; set; } = "room-clear-filters";
    public bool ClearFirst { get; set; }

    // The rest of the search (date, times, Vacant only, the selected room, the booking being changed),
    // as hidden fields, so Apply filters keeps it.
    public IReadOnlyList<KeyValuePair<string, string?>> CarriedFields { get; init; } = [];

    // The search page with the same date and times but no filters.
    public required string ClearFiltersHref { get; init; }

    // The search page with the search as it was when this page opened (the back link).
    public required string ResultsHref { get; init; }
}
