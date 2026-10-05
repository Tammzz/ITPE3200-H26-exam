namespace RoomBooking.ViewModels;

// Model for the _BookingCard partial (Figma Booking / Booking card, Surface=Outlined), used on the
// Dashboard and My bookings. TimeText and DateText are already formatted in campus time
// ("14:00–16:00", "Thu, 1 Oct 2026"); DetailsHref is the booking's details page.
public record BookingCardModel(int BookingId, string Title, string RoomName, string Campus, string TimeText, string DateText, string DetailsHref)
{
    public int HeadingLevel { get; init; } = 2;
}
