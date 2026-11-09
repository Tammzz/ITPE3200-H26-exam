namespace RoomBooking.Models;

//Who can find a booking. Private bookings are only for their members and invitees; Public ones appear in activity search (D15).
public enum BookingVisibility
{
    Private = 0,
    Public = 1
}
