namespace RoomBooking.Service;

public enum ResultsFromStudentCreation
{
    Created,
    InvalidProfile,
    AccountNotFound,
    ProfileAlreadyExists
}

/* The result describes whether the profile is created, invalid, missing its account, or duplicated.
It returns only the profile ID; account-security fields stay inside Identity. */
public record StudentCreationResult(
    ResultsFromStudentCreation Status,
    int? StudentId = null,
    IReadOnlyDictionary<string, string>? FieldErrors = null);
