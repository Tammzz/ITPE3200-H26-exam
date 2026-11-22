using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RoomBooking.DTOs;
using RoomBooking.Service;

namespace RoomBooking.Controllers;

/* The signed-in student's own profile, password and account (spec 02, the API contract's Accounts and profile section).
StudentProfileService and AccountService do the work with Subapp 1's rules and messages. The account always comes from
the token, never from the request. */
[ApiController]
[Route("api/me")]
[Authorize]
public class MeController : ApiControllerBase
{
    private readonly IStudentProfileService _profiles;
    private readonly IAccountService _accounts;

    public MeController(IStudentProfileService profiles, IAccountService accounts)
    {
        _profiles = profiles;
        _accounts = accounts;
    }

    // My profile, and the edit form's starting values.
    [HttpGet("profile")]
    public async Task<ActionResult<ProfileResponse>> GetProfile()
    {
        var profile = await _profiles.GetProfile(UserId);
        // The token check refuses an account without a profile first, so this only happens if it disappears mid-request.
        if (profile == null)
            return Refused(ResultsFromProfileUpdate.ProfileNotFound);
        return ToResponse(profile);
    }

    // Saves the profile and answers with it as saved. The email can't be changed: it belongs to the account.
    [HttpPut("profile")]
    public async Task<ActionResult<ProfileResponse>> UpdateProfile(ProfileUpdateRequest request)
    {
        var result = await _profiles.UpdateProfile(UserId,
            new StudentProfileInput(request.Name, request.Programme, request.GraduationYear));
        if (result.Status == ResultsFromProfileUpdate.InvalidProfile)
            return FieldErrors(result.Status, result.FieldErrors ?? new Dictionary<string, string>());
        if (result.Status != ResultsFromProfileUpdate.Saved)
            return Refused(result.Status); // ProfileNotFound: 404

        var profile = await _profiles.GetProfile(UserId);
        if (profile == null)
            return Refused(ResultsFromProfileUpdate.ProfileNotFound);
        return ToResponse(profile);
    }

    /* Changes the password. On success Identity gives the account a new security stamp, so every token for it ends,
    this one included: the client signs out and opens Sign in. */
    [HttpPut("password")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> ChangePassword(PasswordChangeRequest request)
    {
        var result = await _accounts.ChangePassword(User, request.CurrentPassword, request.NewPassword);
        return result.Status switch
        {
            ResultsFromPasswordChange.Changed => NoContent(),
            ResultsFromPasswordChange.InvalidFields => FieldErrors(result.Status, result.FieldErrors ?? new Dictionary<string, string>()),
            _ => Refused(result.Status) // WrongCurrentPassword 400 without field errors, AccountNotFound 404, Failed 500
        };
    }

    /* Deletes the account with its profile. The service refuses while the student is checked in or organises a booking
    that hasn't ended. Afterwards every token for the account is refused, because the account is gone. */
    [HttpDelete]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> DeleteAccount()
    {
        var result = await _profiles.TryDeleteProfile(UserId, DateTime.UtcNow);
        return result == ResultsFromProfileDeletion.Deleted
            ? NoContent()
            : Refused(result); // CheckedIn and OrganisesUnfinishedBooking 409, ProfileNotFound 404
    }

    // The account from the token. [Authorize] and the token check guarantee a signed-in account, so the id is always there.
    private string UserId => User.FindFirstValue(ClaimTypes.NameIdentifier)!;

    private static ProfileResponse ToResponse(StudentProfileDetails profile) => new()
    {
        Name = profile.Name,
        Email = profile.Email,
        Programme = profile.Programme,
        GraduationYear = profile.GraduationYear
    };
}
