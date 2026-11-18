using RoomBooking.Models;
using RoomBooking.ViewModels;

namespace RoomBooking.Helpers;

/* The status pages of Join a room and the invitation preview (Figma Join a room / ended, released, not-found,
   sign-in-required). back, buttonLabel and buttonHref follow the page the student came from. */
public static class ActivityPages
{
    // Ended or released, from the booking's own ending (see BookingDisplay.WasReleased).
    public static ActivityStatusModel Closed(Booking booking, BackLinkModel back, string buttonLabel, string buttonHref) =>
        BookingDisplay.WasReleased(booking)
            ? new(back, "This booking has been released", "The room is no longer reserved for this activity. You cannot join it.", buttonLabel, buttonHref)
            : new(back, "This activity has ended", "You can no longer join this activity. Choose another public activity.", buttonLabel, buttonHref);

    // A booking that does not exist, is hidden from the student, or an invitation that is no longer there.
    public static ActivityStatusModel NotFound(BackLinkModel back, string lead, string buttonLabel, string buttonHref) =>
        new(back, "Page not found", lead, buttonLabel, buttonHref);

    public const string NotFoundLead = "This page is unavailable. Return to activity search.";

    // Guests: Join a room needs a student account. Sign in comes back to the same address.
    public static ActivityStatusModel SignInRequired(BackLinkModel back, string signInHref) =>
        new(back, "Sign in to join a room", "Activity search and previews require a student account. Sign in to continue.", "Sign in", signInHref);
}
