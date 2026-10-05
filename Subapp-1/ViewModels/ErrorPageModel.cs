namespace RoomBooking.ViewModels;

// Model for Shared/Error (screen 14, Something went wrong). TryAgainHref is where "Try again" leads:
// the page the student came from when it is a page on this site, otherwise My bookings (ReturnAddress).
public record ErrorPageModel(string TryAgainHref);
