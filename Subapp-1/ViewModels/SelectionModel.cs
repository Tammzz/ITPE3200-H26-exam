namespace RoomBooking.ViewModels;

// Model for the _SelectionBar partial (Figma Booking / Selection bar): the room, date and time the student
// has selected on the desktop timeline, and where Continue to booking goes.
// Text is "B-103 · Thu, 1 Oct 2026 · 14:00–16:00". Nothing is saved at this point; Note says what that means
// for the student ("Nothing is reserved yet.", or that the current booking stays reserved while one is edited).
public record SelectionModel(string Text, string ContinueHref, string Note);
