using RoomBooking.DAL;

namespace RoomBooking.ViewModels;

/* The student suggestions under Invite students: the students found and the trimmed text they were found by.
   The view bolds the start of each email that matches the text. */
public record StudentSuggestionsModel(string Typed, IReadOnlyList<StudentSuggestion> Students);
