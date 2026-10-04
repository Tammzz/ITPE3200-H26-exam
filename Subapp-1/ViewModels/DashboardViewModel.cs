namespace RoomBooking.ViewModels;

// Model for Home/Index (Dashboard, screens 00 and 00b). NextBooking is the demo student's first upcoming
// booking, or null when there is none (the 00b empty state). UpcomingCount is the number in "View all (n)".
public record DashboardViewModel(string StudentName, BookingCardModel? NextBooking, int UpcomingCount);
