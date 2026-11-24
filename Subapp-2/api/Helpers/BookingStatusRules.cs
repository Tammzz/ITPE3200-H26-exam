using RoomBooking.Models;
using RoomBooking.Service;

namespace RoomBooking.Helpers;

// Whether a booking can still be joined, and if not, how it ended: the activity preview's status.
public enum BookingStatus
{
    Open,
    Ended,
    Released
}

public static class BookingStatusRules
{
    /* Subapp 1's rule (BookingDisplay.WasReleased): a release ends the booking at its attendance deadline, 15 minutes
       after the start, so a booking that ended at exactly that time counts as released. */
    public static bool WasReleased(Booking booking) => booking.EarlyEndedUtc == booking.StartUtc.AddMinutes(15);

    // Open until the booking ends, by the rule the services use (ParticipationRules.IsOpen), then Released or Ended.
    public static BookingStatus StatusOf(Booking booking, DateTime nowUtc) =>
        ParticipationRules.IsOpen(booking, nowUtc) ? BookingStatus.Open
        : WasReleased(booking) ? BookingStatus.Released
        : BookingStatus.Ended;
}
