using Microsoft.AspNetCore.Mvc.Rendering;

namespace RoomBooking.ViewModels;

// Model for the _RoomFilters partial and the Rooms/Filters page (Filter rooms, mobile and tablet).
// Built by RoomsController; the filter values in Input have already been checked against the rooms.
public class RoomFiltersModel
{
    public required RoomSearchInput Input { get; init; }

    // Dropdown options, each starting with its "Choose …" option. Building lists the chosen campus's buildings
    // and Floor the chosen building's floors; without a parent they hold only the "Choose …" option.
    public required IReadOnlyList<SelectListItem> CampusOptions { get; init; }
    public required IReadOnlyList<SelectListItem> BuildingOptions { get; init; }
    public required IReadOnlyList<SelectListItem> FloorOptions { get; init; }
    public required IReadOnlyList<SelectListItem> MinSeatsOptions { get; init; }

    // A child dropdown stays disabled until its parent is chosen.
    public bool BuildingDisabled => Input.Campus == null;
    public bool FloorDisabled => Input.Building == null;

    // The rest of the search (date, times, Vacant only, the selected room, the booking being changed),
    // as hidden fields, so Apply filters keeps it.
    public IReadOnlyList<KeyValuePair<string, string?>> CarriedFields { get; init; } = [];

    // Book a room with the same date and times but no filters.
    public required string ClearFiltersHref { get; init; }

    // Book a room with the search as it was when this page opened (the back link).
    public required string ResultsHref { get; init; }
}
