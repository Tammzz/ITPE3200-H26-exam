using RoomBooking.Models;

namespace RoomBooking.Service;

//What the signed-in student may do with one booking on the booking pages. The controllers turn each value into a page or a status code.
public enum BookingAccess
{
    Hidden, //The booking does not exist, is a campus block, or is Private and the student has no row in it (404).
    Denied, //The student can know the booking exists but may not open it: a pending invitee, or anyone on a Public booking (403).
    Member, //A joined or checked-out member who is not the organiser: reads the booking page, but cannot edit or cancel it.
    Organiser //The current organiser: every booking page and action.
}

//Booking is null when the access is Hidden. It is loaded with its room and organiser.
public record BookingAccessResult(BookingAccess Access, Booking? Booking);
