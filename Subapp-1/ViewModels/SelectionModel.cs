namespace RoomBooking.ViewModels;

// Model for the _SelectionBar partial (Figma Booking / Selection bar): the room, date and time the student
// has selected on the desktop timeline, and where Continue to booking goes.
// Text is "B-103 · Thu, 1 Oct 2026 · 14:00–16:00". Nothing is saved at this point.
public record SelectionModel(string Text, string ContinueHref);
