namespace RoomBooking.ViewModels;

// Model for Home/Index (Dashboard, screens 00 and 00b). StudentName is the signed-in student's profile name.
// NextBooking is their first upcoming booking, or null when there is none (the 00b empty state).
// UpcomingCount is the number in "View all (n)".
public record DashboardViewModel(string StudentName, BookingCardModel? NextBooking, int UpcomingCount)
{
    // "Account created. You are signed in." on the first visit after registration (Figma Account / registered).
    public BannerModel? Banner { get; init; }
}
