using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace RoomBooking.ViewModels;

/* "Book a room" when the chosen room and time can no longer be booked (Figma Account / booking-unavailable and
   booking-stale). The controller fills in the text, so the view only prints it. Find available rooms sends
   the three fields to GET /Bookings/FindRooms, which opens Book a room with them. */
public class SelectionUnavailableViewModel
{
    public required string Lead { get; init; }
    public required BannerModel Banner { get; init; }
    public required SelectionInput Input { get; init; }
    public required IReadOnlyList<SelectListItem> RoomOptions { get; init; }
    public required IReadOnlyList<SelectListItem> DateOptions { get; init; }
    public required IReadOnlyList<SelectListItem> TimeOptions { get; init; }

    // The protected draft of what was typed on Add booking details, when there is one. It travels on to
    // Book a room, so choosing another room or time brings the title, labels and invited students back.
    public string? Draft { get; init; }
}

// The three fields. Time is one range, such as "14:00-16:00", as the design shows it.
public class SelectionInput
{
    [Display(Name = "Room")]
    public int? RoomId { get; set; }

    [Display(Name = "Date")]
    public string? Date { get; set; } // yyyy-MM-dd, the dropdown's option values

    [Display(Name = "Time")]
    public string? Time { get; set; }
}
