namespace RoomBooking.ViewModels;

// Model for the _SelectionBar partial (Figma Booking / Selection bar): the room, date and time the student
// has selected on the desktop timeline, and where Continue to booking goes.
/* Text is "B-103 · Thu, 1 Oct 2026 · 14:00–16:00". Nothing is saved at this point. Note is only set while a
   booking is edited, to say its current room and time stay reserved. It is null for a new booking.
   ContinueLabel is "Continue to booking", or "Sign in to book room" for a guest, whose ContinueHref then
   opens Sign in with the booking form as the return address. */
public record SelectionModel(string Text, string ContinueHref, string? Note, string ContinueLabel);
