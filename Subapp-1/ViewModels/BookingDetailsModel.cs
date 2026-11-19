namespace RoomBooking.ViewModels;

// The tabs on the booking page.
public enum BookingPageTab
{
    Overview,
    Members,
    Chat
}

/* The booking page (Figma Manage / organiser-overview, Join a room / members and Join a room / chat), and the
   same page under a confirmation dialog (Cancel booking, or Delete message on the Chat tab). The controller builds
   every text in campus time, so the view only prints.
   Information is the rows under the title: programme, course, date and time, and room. */
public record BookingDetailsModel(
    int BookingId,
    string Title,
    BackLinkModel Back,
    InfoListModel Information,
    BookingPageTab Tab,
    string OverviewHref,
    string MembersHref,
    string ChatHref)
{
    // Overview: the description (null without one), the room's seats and equipment, and the directions.
    public string? About { get; init; }
    public string RoomInformation { get; init; } = "";
    public FloorPlanModel? Directions { get; init; }

    // Overview: the attendance card above About this booking. Null for a student with no membership to show.
    public AttendanceCardModel? Attendance { get; init; }

    /* The organiser's actions. Edit booking until the booking ends; Cancel booking until it starts; End booking
       from the start until it ends. Null hides them. */
    public string? EditHref { get; init; }
    public string? CancelHref { get; init; }
    public string? EndHref { get; init; }
    public bool HasActions => EditHref != null || CancelHref != null || EndHref != null;

    /* The attendance card's Check in, Check out or Rejoin is the page's only main action, so Edit booking is Secondary
       beside it (Figma Attend / *). With nothing on the card, Edit booking is Primary (Manage / organiser-overview). */
    public bool EditIsPrimary => Attendance?.Action == null;

    // Members tab.
    public BookingMembersModel? Members { get; init; }

    // Chat tab.
    public BookingChatModel? Chat { get; init; }

    /* A confirmation dialog over the page, with its own address so it works without JavaScript: "Cancel booking?",
       "Check out?" or "End booking?" over the Overview (GET /Bookings/Delete/{id}, /Bookings/CheckOut/{id},
       /Bookings/End/{id}) or "Delete message?" over the Chat tab (GET /Bookings/{id}/Messages/{messageId}/Delete).
       Its first action posts; its second (Keep booking, Stay checked in or Keep message) goes to CloseHref,
       where Escape goes too. */
    public MessagePanelModel? Dialog { get; init; }
    public string? CloseHref { get; init; }
    public bool ShowDialog => Dialog != null;

    /* A banner at the top of the open tab: an error after a refused cancellation or invitation, or the information
       "You joined …" and "You accepted the invitation to …" after Join activity or Accept invitation. */
    public BannerModel? Banner { get; init; }

    /* The button at the end of a member's Overview ("Back to activities"). Null for the organiser, who has Edit
       booking there, and while the attendance card has an action. */
    public BackLinkModel? BackButton { get; init; }
}

/* The Members tab: how many seats are taken, the members, and the invitations that still hold a seat.
   BackLabel is "Back to My bookings" (or the page the booking was opened from) at the end of the tab. */
public record BookingMembersModel(string SeatsText, IReadOnlyList<MemberRowModel> Joined,
    IReadOnlyList<MemberRowModel> Invited, string BackLabel, string BackHref)
{
    // Invite students, for the organiser while the booking has not ended. Null hides it.
    public InviteBlockModel? Invite { get; init; }
}

// The Invite students block: where Add posts, the email kept after a refusal and the message under the field.
public record InviteBlockModel(string ActionHref, string? Email, string? Error, string SuggestHref);

// One person on the Members tab: initials in the avatar, name, role line ("Organiser · You") and status ("Joined").
public record MemberRowModel(string Initials, string Name, string Role, string Status);
