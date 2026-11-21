namespace RoomBooking.Models;

//What a row in Bookings stands for. Students can only create, edit and delete StudentBooking rows.
//Teaching, Exam and Maintenance are campus blocks: they make a room Unavailable on the Book a room timeline
//and take part in the same overlap check, so nobody can book a room while it is blocked.
public enum BookingType
{
    StudentBooking = 0,
    Teaching = 1,
    Exam = 2,
    Maintenance = 3
}
