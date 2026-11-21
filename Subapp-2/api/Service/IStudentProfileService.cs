namespace RoomBooking.Service;

/* Own-profile reads and updates. Email belongs to Identity and is read-only here.
The caller passes the signed-in account ID from the cookie, never a Student ID or account ID from a form. */
public interface IStudentProfileService
{
    // Null means the account has no Student profile. The caller signs out and shows the account-unavailable page.
    Task<StudentProfileDetails?> GetProfile(string userId);

    Task<ProfileUpdateResult> UpdateProfile(string userId, StudentProfileInput profile);

    /* Refuses while the student is checked in or organises an unfinished booking (spec 03). Otherwise removes their invitations,
    leaves their unfinished bookings, and deletes the Student profile and the Identity account in one transaction.
    Other devices are signed out on their next request. The caller signs this request out with IAccountService.SignOut. */
    Task<ResultsFromProfileDeletion> TryDeleteProfile(string userId, DateTime nowUtc);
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

public enum ResultsFromProfileDeletion
{
    Deleted,                    // The Student profile and Identity account are gone. Shared history shows Deleted user
    CheckedIn,                  // Blocked: checked in to a booking that has not ended. Nothing changed
    OrganisesUnfinishedBooking, // Blocked: organises a booking that has not ended. Nothing changed
    ProfileNotFound
}
