namespace RoomBooking.ViewModels;

// Model for Shared/Error (screen 14, Something went wrong). TryAgainHref is where "Try again" leads:
// the page the student came from when it is a page on this site, otherwise My bookings (ReturnAddress).
// ChangeMayHaveSaved is true when a form post failed on the server: the failure may have come after the
// save, so the page must not say whether anything was saved.
public record ErrorPageModel(string TryAgainHref, bool ChangeMayHaveSaved = false);
