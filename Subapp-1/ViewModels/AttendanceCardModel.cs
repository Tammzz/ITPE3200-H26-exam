namespace RoomBooking.ViewModels;

/* The attendance card at the top of the booking Overview (Figma Booking / Attendance status): a title, one sentence
   and at most one action. The controller writes every text in campus time, so the view only prints. */
public record AttendanceCardModel(string Title, string Description)
{
    // Check in, Check out or Rejoin. Null when the booking is upcoming, ended or released.
    public AttendanceActionModel? Action { get; init; }
}

/* The card's action. Check in and Rejoin are Primary forms that post straight away. Check out is a Secondary link
   to its confirmation dialog. Id is the element id, so closing a dialog can bring focus back to the button. */
public record AttendanceActionModel(string Label, string Href, bool IsPost, bool Primary, string Id);
