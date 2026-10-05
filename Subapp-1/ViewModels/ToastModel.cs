namespace RoomBooking.ViewModels;

// Model for the _Toast partial: the short success message a controller left in TempData["Toast"]
// (for example "Changes saved"). The view reads TempData and passes the text on.
public record ToastModel(string Message);
