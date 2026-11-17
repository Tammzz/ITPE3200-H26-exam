namespace RoomBooking.ViewModels;

// The tabs on the booking page. Chat is added with the chat pages.
public enum BookingPageTab
{
    Overview,
    Members
}

/* The booking page (Figma Manage / organiser-overview, Join a room / members), and the same page under the
   Cancel booking dialog. The controller builds every text in campus time, so the view only prints.
   Information is the rows under the title: programme, course, date and time, and room. */
public record BookingDetailsModel(
    int BookingId,
    string Title,
    BackLinkModel Back,
    InfoListModel Information,
    BookingPageTab Tab,
    string OverviewHref,
    string MembersHref)
{
    // Overview: the description (null without one), the room's seats and equipment, and the directions.
    public string? About { get; init; }
    public string RoomInformation { get; init; } = "";
    public FloorPlanModel? Directions { get; init; }

    // The organiser's actions. Edit booking until the booking ends; Cancel booking until it starts. Null hides them.
    public string? EditHref { get; init; }
    public string? CancelHref { get; init; }
    public bool HasActions => EditHref != null || CancelHref != null;

    // Members tab.
    public BookingMembersModel? Members { get; init; }

    // Set on GET /Bookings/Delete/{id}: the "Cancel booking?" dialog over the Overview.
    // Its first action posts the cancellation; its second, Keep booking, goes to KeepHref.
    public MessagePanelModel? CancelDialog { get; init; }
    public string? KeepHref { get; init; }
    public bool ShowCancelDialog => CancelDialog != null;

    // An error banner above the Overview, after a refused cancellation.
    public BannerModel? Banner { get; init; }
}

/* The Members tab: how many seats are taken, the members, and the invitations that still hold a seat.
   BackHref is "Back to My bookings" (or the page the booking was opened from) at the end of the tab. */
public record BookingMembersModel(string SeatsText, IReadOnlyList<MemberRowModel> Joined,
    IReadOnlyList<MemberRowModel> Invited, string BackLabel, string BackHref);

// One person on the Members tab: initials in the avatar, name, role line ("Organiser · You") and status ("Joined").
public record MemberRowModel(string Initials, string Name, string Role, string Status);
