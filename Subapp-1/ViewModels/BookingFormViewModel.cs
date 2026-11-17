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

    // Edit booking after the start or any check-in: the room and time can't change. The form then shows them
    // read-only, without Change room, under an information banner (Figma Manage / edit-locked).
    public bool RoomTimeLocked { get; init; }

    public bool EditTime { get; init; }

    /* The times were valid but refused, because the organiser is already in another booking then (Figma
       Book / organiser-busy). The open card then also offers Cancel, as after Edit. Other server errors keep
       the fields open without it, because the entered times need correcting. */
    public bool TimeRefused { get; init; }
    public required string DateText { get; init; }
    public required string TimeText { get; init; }
    public required IReadOnlyList<SelectListItem> DateOptions { get; init; }
    public required IReadOnlyList<SelectListItem> StartOptions { get; init; }
    public required IReadOnlyList<SelectListItem> EndOptions { get; init; }

    // Programme, then the courses grouped by programme. booking-form.js shows only the chosen programme's group.
    public required IReadOnlyList<SelectListItem> ProgrammeOptions { get; init; }
    public required IReadOnlyList<SelectListItem> CourseOptions { get; init; }

    // The students added under Invite students, in the order they were added (Add booking details only).
    public IReadOnlyList<InviteeRowModel> Invitees { get; init; } = [];
}

// One invited student on Add booking details: the name from their profile and the email as it was added.
// Index is the student's place in the list, which Remove posts back. Error is set when the email stopped
// being usable after it was added, for example when that account was deleted.
public record InviteeRowModel(int Index, string Email, string? Name, string? Error);

// Review is a read-only summary plus the input that Confirm must validate again.
public record BookingReviewViewModel(BookingFormInput Input, BookingReceiptModel Receipt, string BackHref);

// All display strings and the allowlisted floor-plan filename are prepared outside Razor.
// Visibility, Activity and Invited are the extra rows on Check your booking. Room reserved leaves them out.
public record BookingReceiptModel(string Title, string? Description, string RoomName, string Location,
    string DateText, string TimeText, string TicketTime, string BookedBy, string? FloorPlan, int BookingId = 0)
{
    // The same room and location as the _FloorPlan partial takes them.
    public FloorPlanModel Directions => new(RoomName, Location, FloorPlan);

    public string? Visibility { get; init; }
    public string? Activity { get; init; }
    public string? Invited { get; init; }
}
