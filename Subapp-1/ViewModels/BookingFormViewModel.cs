using Microsoft.AspNetCore.Mvc.Rendering;

namespace RoomBooking.ViewModels;

// One model and one field set serve every viewport; time controls expand when correction is needed.
// Add booking details and Edit booking share it: IsEdit picks the edit form's pieces, and BookingId is the
// booking being edited (it travels in the route, never as a form field).
public class BookingFormViewModel
{
    public required BookingFormInput Input { get; init; }
    public required RoomSummaryModel Room { get; init; }
    public bool IsEdit { get; init; }
    public int? BookingId { get; init; }
    public BannerModel? Banner { get; init; }
    public bool Clash { get; init; }
    public bool EditTime { get; init; }
    public required string DateText { get; init; }
    public required string TimeText { get; init; }
    public required IReadOnlyList<SelectListItem> DateOptions { get; init; }
    public required IReadOnlyList<SelectListItem> StartOptions { get; init; }
    public required IReadOnlyList<SelectListItem> EndOptions { get; init; }
}

// Review is a read-only summary plus the input that Confirm must validate again.
public record BookingReviewViewModel(BookingFormInput Input, BookingReceiptModel Receipt, string BackHref);

// All display strings and the allowlisted floor-plan filename are prepared outside Razor.
public record BookingReceiptModel(string Title, string? Description, string RoomName, string Location,
    string DateText, string TimeText, string TicketTime, string BookedBy, string? FloorPlan, int BookingId = 0)
{
    // The same room and location as the _FloorPlan partial takes them.
    public FloorPlanModel Directions => new(RoomName, Location, FloorPlan);
}
