using Microsoft.AspNetCore.Identity;
using RoomBooking.DAL;
using RoomBooking.Helpers;

namespace RoomBooking.Service;

public class StudentProfileService : IStudentProfileService
{
    private readonly IStudentRepository _students;
    private readonly UserManager<IdentityUser> _users;
    private readonly ILogger<StudentProfileService> _logger;

    public StudentProfileService(IStudentRepository students, UserManager<IdentityUser> users, ILogger<StudentProfileService> logger)
    {
        _students = students;
        _users = users;
        _logger = logger;
    }

    public async Task<StudentProfileDetails?> GetProfile(string userId)
    {
        // The profile fields come from Student and the email from Identity, which owns it.
        var student = await _students.FindStudentByUserId(userId);
        var user = student == null ? null : await _users.FindByIdAsync(userId);
        if (student == null || user == null)
        {
            _logger.LogError("[StudentProfileService] Account {UserId} has no Student profile.", userId);
            return null;
        }

        return new(student.Name, user.Email ?? string.Empty, student.Programme, student.GraduationYear);
    }

    public async Task<ProfileUpdateResult> UpdateProfile(string userId, StudentProfileInput profile)
    {
        ArgumentNullException.ThrowIfNull(profile);
        // The same trimming, programme labels and field rules as registration.
        var normalised = StudentProfileValidator.Normalise(profile);
        var errors = StudentProfileValidator.Validate(normalised);
        if (errors.Count > 0)
            return new(ResultsFromProfileUpdate.InvalidProfile, errors);

        if (!await _students.UpdateStudentProfile(userId, normalised.Name!, normalised.Programme!, normalised.GraduationYear))
        {
            _logger.LogError("[StudentProfileService] Account {UserId} has no Student profile to update.", userId);
            return new(ResultsFromProfileUpdate.ProfileNotFound);
        }

        return new(ResultsFromProfileUpdate.Saved);
    }
}
