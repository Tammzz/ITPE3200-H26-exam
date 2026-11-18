namespace RoomBooking.ViewModels;

// Model for Home/Index (Dashboard). StudentName is the signed-in student's profile name.
// NextBooking is their first upcoming booking, or null when there is none (the page then leaves out Next booking).
// UpcomingCount is the number in "View all (n)".
public record DashboardViewModel(string StudentName, BookingCardModel? NextBooking, int UpcomingCount)
{
    // "Account created. You are signed in." on the first visit after registration (Figma Account / registered).
    public BannerModel? Banner { get; init; }

    // Invitations (n): the soonest invitation the student can still answer, and how many there are.
    // Null when there is none, and the page then leaves the section out (Figma Join a room / dashboard-no-invitations).
    public InvitationCardModel? NextInvitation { get; init; }
    public int InvitationCount { get; init; }

    // "Invitation declined" after a decline from the Dashboard (Figma Join a room / invite-declined).
    public string? Toast { get; init; }

    // "Decline invitation?" over the Dashboard (decline={bookingId} in the address), and where Keep invitation goes.
    public MessagePanelModel? Dialog { get; init; }
    public string? CloseHref { get; init; }
}
