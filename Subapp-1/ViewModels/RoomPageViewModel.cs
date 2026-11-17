using Microsoft.AspNetCore.Mvc.Rendering;

namespace RoomBooking.ViewModels;

// Model for Rooms/Details (the room page on mobile and tablet). Built by RoomsController; the view only prints it.
public class RoomPageViewModel
{
    public required int RoomId { get; init; }

    // The page heading: "Room A-204".
    public required string Title { get; init; }

    // Back to Book a room with the date, times and the booking being changed.
    public required BackLinkModel Back { get; init; }

    // Shown after Continue to booking found a problem: a date or time error, or the room being taken.
    public BannerModel? Banner { get; init; }

    // Campus, building and floor, and seats (Figma Room / Identity), and the room's own equipment.
    // Equipment is null when the room has none, so the section is left out.
    public required InfoListModel Location { get; init; }
    public InfoListModel? Equipment { get; init; }

    // The date and times as the page uses them, and the options for their dropdowns.
    // The values are "yyyy-MM-dd" and "HH:mm".
    public required RoomPageInput Input { get; init; }
    public required IReadOnlyList<SelectListItem> DateOptions { get; init; }
    public required IReadOnlyList<SelectListItem> StartOptions { get; init; }
    public required IReadOnlyList<SelectListItem> EndOptions { get; init; }

    // The chosen day's timeline with this room as its one column.
    public required TimelineGridModel Timeline { get; init; }

    // "Continue to booking" for a signed-in student, "Sign in to book room" for a guest.
    public required string ContinueLabel { get; init; }

    // The line under Continue to booking while a booking's room is being changed. Null for a new booking.
    public string? ReserveNote { get; init; }

    // "Step 1 of 3" above the title, as on Book a room. Null for guests and for a room change on an existing booking.
    public string? StepText { get; init; }

    // Back to the booking form the student came from, with what was typed there. Null on an ordinary visit.
    public string? CancelHref { get; init; }
}
