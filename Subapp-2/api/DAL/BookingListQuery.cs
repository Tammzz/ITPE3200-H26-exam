namespace RoomBooking.DAL;

public enum BookingTab
{
    Upcoming, //Bookings that have not ended yet, including one in progress.
    Past // Bookings that have ended.
}

//What the My bookings page asks for: one student's bookings on a tab, with optional search and date range.
public class BookingListQuery
{
    public int StudentId { get; set; } //From the signed-in account, never from a form.
    public BookingTab Tab { get; set; } = BookingTab.Upcoming;
    public string? Search { get; set; } //Matches the booking title or the room name.
    public DateTime? FromUtc { get; set; } //Date range start (inclusive). "Any time" leaves both dates null.
    public DateTime? ToUtc { get; set; } //Date range end (exclusive).
    public DateTime NowUtc { get; set; } = DateTime.UtcNow; //Splits Upcoming from Past.
}
