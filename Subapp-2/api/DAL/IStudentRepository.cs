using Microsoft.EntityFrameworkCore.Storage;
using RoomBooking.Models;

namespace RoomBooking.DAL;

/* This interface shares Student data access between invitations and registration.
The creation method returns a status so the service can distinguish a duplicate from a database failure. */
public interface IStudentRepository
{
    Task<Student?> FindStudentByEmail(string email);
    /* Student suggestions (D21): at most limit students whose account email starts with emailStart, sorted by email,
    leaving out the given students and emails. Only names and emails are read. */
    Task<IReadOnlyList<StudentSuggestion>> FindStudentsByEmailStart(string emailStart, IReadOnlyCollection<int> excludedStudentIds,
        IReadOnlyCollection<string> excludedEmails, int limit);
    Task<Student?> FindStudentByUserId(string userId);
    /* False means the account already has a profile, including a concurrent duplicate.
    Other database failures reach the registration transaction and trigger a rollback. */
    Task<bool> TryCreateStudent(Student student);
    // Registration saves the Identity account and Student profile in this one transaction.
    Task<IDbContextTransaction> StartTransaction();
    // Saves the editable profile fields. False means the account has no Student profile.
    Task<bool> UpdateStudentProfile(string userId, string name, string programme, int? graduationYear);
    // Account deletion: deletes the Student. Shared history keeps its rows with the student cleared. False means there was no Student.
    Task<bool> DeleteStudent(int studentId);
}
