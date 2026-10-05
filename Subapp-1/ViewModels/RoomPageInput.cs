namespace RoomBooking.ViewModels;

// The room page's form, bound from the query string (GET /Rooms/Details/{id}), so every state has its own
// address. The room id comes from the route. Date and times are campus time (Europe/Oslo).
// A plain visit gets a missing or unusable date or time replaced with the default; Continue to booking
// validates the values as they were sent.
public class RoomPageInput
{
    public DateOnly? Date { get; set; }
    public TimeOnly? Start { get; set; }
    public TimeOnly? End { get; set; }

    public int? BookingId { get; set; } // Set while a room is being changed for an existing booking.
    // Carried through time changes and Continue; Cancel restores the snapshot without these new selections.
    public string? Draft { get; set; }
    public string? DraftReturn { get; set; }

    // True when the form was sent with Continue to booking (the button's own name and value).
    // A reload after a changed dropdown leaves it out, so it only refreshes the timeline.
    public bool Continue { get; set; }
}
