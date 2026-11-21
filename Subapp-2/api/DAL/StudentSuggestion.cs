namespace RoomBooking.DAL;

//One student in the suggestion menu under Invite students (D21): only the name and the account email, nothing else about the student.
public record StudentSuggestion(string Name, string Email);
