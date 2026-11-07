using Microsoft.AspNetCore.Identity;
using RoomBooking.DAL;
using RoomBooking.Helpers;
using RoomBooking.Models;

namespace RoomBooking.Service;

public class StudentCreationService : IStudentCreationService
{
    private readonly IStudentRepository _students;
    private readonly UserManager<IdentityUser> _users;

    public StudentCreationService(IStudentRepository students, UserManager<IdentityUser> users)
    {
        _students = students;
        _users = users;
    }

    public async Task<StudentCreationResult> TryCreateStudent(string userId, StudentProfileInput profile)
    {
        ArgumentNullException.ThrowIfNull(profile);
        /* Normalise first so validation and persistence use the same trimmed name and programme label.
        The validator returns field-specific errors, which lets the MVC layer keep them beside the form fields. */
        var normalised = StudentProfileValidator.Normalise(profile);
        var errors = StudentProfileValidator.Validate(normalised);
        if (errors.Count > 0)
            return new(ResultsFromStudentCreation.InvalidProfile, FieldErrors: errors);

        /* The profile can only link to an existing Identity account.
        This prevents a Student row from being created without the account that owns it. */
        if (string.IsNullOrWhiteSpace(userId) || await _users.FindByIdAsync(userId) == null)
            return new(ResultsFromStudentCreation.AccountNotFound);

        /* UserId is unique, so an account can have only one Student profile.
        This lookup returns the expected result before the repository handles a concurrent duplicate. */
        if (await _students.FindStudentByUserId(userId) != null)
            return new(ResultsFromStudentCreation.ProfileAlreadyExists);

        // Copy only the validated profile values into the domain entity.
        var student = new Student
        {
            UserId = userId,
            Name = normalised.Name!,
            Programme = normalised.Programme!,
            GraduationYear = normalised.GraduationYear
        };

        /* Registration starts the surrounding transaction. This save joins it, so the Identity account
        and Student profile commit together or roll back before sign-in. */
        if (!await _students.TryCreateStudent(student))
            return new(ResultsFromStudentCreation.ProfileAlreadyExists);

        // The repository sets StudentId when the new row is saved.
        return new(ResultsFromStudentCreation.Created, student.StudentId);
    }
}
