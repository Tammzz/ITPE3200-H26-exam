using System.ComponentModel.DataAnnotations;
using RoomBooking.Models;

namespace RoomBooking.ViewModels;

// Only editable booking data is bound. Identity, booking type and generated id come from the server.
public class BookingFormInput
{
    public int RoomId { get; set; }

    [Display(Name = "Booking title")]
    [Required(ErrorMessage = "Enter a booking title.")]
    [StringLength(80, ErrorMessage = "Use 80 characters or fewer.")]
    public string Title { get; set; } = "";

    [Display(Name = "Description (optional)")]
    [StringLength(300, ErrorMessage = "Use 300 characters or fewer.")]
    public string? Description { get; set; }

    // Required and cross-field time rules live in BookingTimeValidator, including binder failures.
    public DateOnly? Date { get; set; }
    public TimeOnly? Start { get; set; }
    public TimeOnly? End { get; set; }

    /* Who can join and the optional activity labels. The controller checks them against ActivityOptions,
       and the booking service checks them again when it saves. */
    public BookingVisibility Visibility { get; set; } = BookingVisibility.Private;

    [Display(Name = "Programme (optional)")]
    public string? ActivityProgramme { get; set; }

    [Display(Name = "Course (optional)")]
    public string? CourseCode { get; set; }

    /* Invite students, on Add booking details only. Invitees are the emails already added to the list; they travel
       as hidden fields, so the controller checks them again with the booking service on Review and Confirm.
       InviteeEmail is the email typed in the search field and not yet added. */
    public List<string> Invitees { get; set; } = [];

    [Display(Name = "Student email")]
    public string? InviteeEmail { get; set; }
}

// Navigation captures unfinished input without requiring a valid booking.
// BookingId is set by Change room on Edit booking (it travels in the button's address, not as a field);
// Add booking details leaves it out.
public class BookingNavigationInput
{
    public BookingFormInput Input { get; set; } = new();
    public string Command { get; set; } = "";
    public int? BookingId { get; set; }
}
