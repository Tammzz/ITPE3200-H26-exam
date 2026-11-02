using RoomBooking.Models;

namespace RoomBooking.Helpers;

// Presentation data for the basic-app screens until full-app accounts are implemented (see docs/product/PRODUCT.md).
//The booking form has no name field, so new bookings are made in this demo student's name,
//and My bookings only lists this student's bookings.
public static class DemoStudent
{
    public const string Name = "Miya Cruz";

    //A booking is the demo student's own when it is a student booking in her name: the same rule My bookings
    //lists by. The booking pages answer 404 for anything else (other students' bookings and campus blocks).
    public static bool Owns(Booking booking) =>
        booking.Name == Name && booking.Type == BookingType.StudentBooking;
}
