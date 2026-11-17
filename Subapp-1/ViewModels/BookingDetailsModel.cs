namespace RoomBooking.ViewModels;

// Booking details (screen 04), and the same page under the delete dialog (screen 08).
// The controller builds every text in campus time, so the view only prints.
// Info is the booking as an icon + text list with the booking title as its heading: organiser, room,
// location, date and time, and the description when there is one.
public record BookingDetailsModel(
    int BookingId,
    BackLinkModel Back,
    InfoListModel Info,
    FloorPlanModel Directions,
    string? EditHref,
    string? DeleteHref)
{
    // Only the organiser gets the Edit and Delete links. Members read the same page without them.
    public bool CanManage => EditHref != null && DeleteHref != null;

    // Set on GET /Bookings/Delete/{id}: the "Delete booking?" dialog shown over the page.
    // Its first action posts the delete; its second, Keep booking, goes to KeepHref.
    public MessagePanelModel? DeleteDialog { get; init; }

    // Booking details again, at the Delete booking button, so focus returns to where the student was.
    public string? KeepHref { get; init; }

    public bool ShowDeleteDialog => DeleteDialog != null;
}
