namespace RoomBooking.Service;

/* Own-profile reads and updates. Email belongs to Identity and is read-only here.
The caller passes the signed-in account ID from the cookie, never a Student ID or account ID from a form. */
public interface IStudentProfileService
{
    // Null means the account has no Student profile. The caller signs out and shows the account-unavailable page.
    Task<StudentProfileDetails?> GetProfile(string userId);

    Task<ProfileUpdateResult> UpdateProfile(string userId, StudentProfileInput profile);
}

public record StudentProfileDetails(string Name, string Email, string Programme, int? GraduationYear);

public enum ResultsFromProfileUpdate
{
    Saved,
    InvalidProfile, // FieldErrors holds the messages. Nothing was saved
    ProfileNotFound
}

public record ProfileUpdateResult(
    ResultsFromProfileUpdate Status,
    IReadOnlyDictionary<string, string>? FieldErrors = null);
