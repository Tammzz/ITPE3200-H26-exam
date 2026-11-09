namespace RoomBooking.Models;

public enum ParticipantStatus
{

    Invited = 0, // The student has been invited to the booking but has not yet joined.
    Joined = 1, // The student has joined the booking, they may or may not be checked in right now.
    CheckedOut = 2, // The student has checked out of the booking.
}