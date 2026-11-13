using Microsoft.AspNetCore.Identity;
using RoomBooking.DAL;
using RoomBooking.Helpers;

namespace RoomBooking.Service;

public class StudentProfileService : IStudentProfileService
{
    private readonly IStudentRepository _students;
    private readonly IAttendanceRepository _attendance;
    private readonly IBookingRepository _bookings;
    private readonly IParticipantRepository _participants;
    private readonly UserManager<IdentityUser> _users;
    private readonly ILogger<StudentProfileService> _logger;

    public StudentProfileService(IStudentRepository students, IAttendanceRepository attendance, IBookingRepository bookings,
        IParticipantRepository participants, UserManager<IdentityUser> users, ILogger<StudentProfileService> logger)
    {
        _students = students;
        _attendance = attendance;
        _bookings = bookings;
        _participants = participants;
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

    public async Task<ResultsFromProfileDeletion> TryDeleteProfile(string userId, DateTime nowUtc)
    {
        // Started before the checks, so a check-in or a new booking saved at the same moment cannot slip in between the checks and the deletion.
        // The repositories and UserManager share this request's DbContext, so this one transaction covers every write below (spec 03).
        // Later change (S05T07): run the due-release check first, so a booking that should already be released counts as ended.
        await using var transaction = await _students.StartTransaction();

        var student = await _students.FindStudentByUserId(userId);
        var user = student == null ? null : await _users.FindByIdAsync(userId);
        if (student == null || user == null)
        {
            _logger.LogError("[StudentProfileService] Account {UserId} has no Student profile to delete.", userId);
            return ResultsFromProfileDeletion.ProfileNotFound;
        }

        // Checked in first: checking out as organiser can hand the role over or end the booking, which may clear the second blocker too.
        if (await _attendance.IsStudentCheckedIn(student.StudentId, nowUtc)) return ResultsFromProfileDeletion.CheckedIn;
        if (await _bookings.OrganisesUnfinishedBooking(student.StudentId, nowUtc)) return ResultsFromProfileDeletion.OrganisesUnfinishedBooking;

        await _participants.RemoveInvitationsForStudent(student.StudentId);
        await _participants.EndActiveMemberships(student.StudentId, nowUtc);

        // The Student first: its bookings, participant rows and messages stay, with the student cleared, and show as Deleted user.
        if (!await _students.DeleteStudent(student.StudentId)) return ResultsFromProfileDeletion.ProfileNotFound;
        // Then the Identity account. Its cookies on other devices fail their next security-stamp check (AccountSession).
        var deleted = await _users.DeleteAsync(user);
        if (!deleted.Succeeded)
            throw new InvalidOperationException($"Identity could not delete account {userId}: {string.Join(", ", deleted.Errors.Select(e => e.Code))}");

        await transaction.CommitAsync();
        return ResultsFromProfileDeletion.Deleted;
    }
}
