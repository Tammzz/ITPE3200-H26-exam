namespace RoomBooking.Service;

public interface IStudentCreationService
{
    /* userId links the new profile to the Identity account, not to form input.
    The registration flow supplies it after Identity creates the account. */
    Task<StudentCreationResult> TryCreateStudent(string userId, StudentProfileInput profile);
}
