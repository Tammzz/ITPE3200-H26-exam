namespace RoomBooking.Service;

/* The input contains only editable profile fields.
Registration supplies the Identity account ID separately, so a form cannot choose the account link. */
public record StudentProfileInput(string? Name, string? Programme, int? GraduationYear);
