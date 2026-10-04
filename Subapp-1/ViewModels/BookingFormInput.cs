using System.ComponentModel.DataAnnotations;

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
}

// Navigation captures unfinished input without requiring a valid booking.
public class BookingNavigationInput
{
    public BookingFormInput Input { get; set; } = new();
    public string Command { get; set; } = "";
}
