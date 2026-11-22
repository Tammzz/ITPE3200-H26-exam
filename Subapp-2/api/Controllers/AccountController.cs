using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using RoomBooking.DTOs;
using RoomBooking.Helpers;
using RoomBooking.Service;

namespace RoomBooking.Controllers;

/* Registering, signing in and signing out (spec 02, the API contract's Accounts and profile section). AccountService
does the work with Subapp 1's rules and messages, and these endpoints turn its results into status codes and DTOs. */
[ApiController]
[Route("api/account")]
public class AccountController : ApiControllerBase
{
    private readonly IAccountService _accounts;

    public AccountController(IAccountService accounts)
    {
        _accounts = accounts;
    }

    // Creates the account and signs the student in. 3 a minute per network address.
    [HttpPost("register")]
    [EnableRateLimiting(AccountRateLimits.Register)]
    [ProducesResponseType<SignInResponse>(StatusCodes.Status201Created)]
    public async Task<ActionResult<SignInResponse>> Register(RegisterRequest request)
    {
        var result = await _accounts.Register(request.Email, request.Password,
            new StudentProfileInput(request.Name, request.Programme, request.GraduationYear));

        if (result.Status == ResultsFromRegistration.Registered)
            return Created("/api/me/profile", ToResponse(result.Token!)); // Register always gives a token with Registered

        if (result.Status == ResultsFromRegistration.InvalidFields)
        {
            var problem = FieldErrors(result.Status, result.FieldErrors ?? new Dictionary<string, string>());
            // Lets the client add the Sign in link beside the email's message, as Subapp 1 does.
            if (result.EmailAlreadyRegistered && problem.Value is ProblemDetails details)
                details.Extensions["emailRegistered"] = true;
            return problem;
        }

        return Refused(result.Status); // Failed: 500, and nothing was saved
    }

    /* Signs a student in. 3 a minute per network address. The fields are checked first, as in Subapp 1: these problems
    say nothing about which accounts exist, and the account isn't looked up, so they never count towards the lockout. */
    [HttpPost("login")]
    [EnableRateLimiting(AccountRateLimits.SignIn)]
    public async Task<ActionResult<SignInResponse>> Login(LoginRequest request)
    {
        var errors = new Dictionary<string, string>();
        if (AccountFields.EmailFormatError(request.Email?.Trim() ?? "") is string emailError)
            errors[AccountFields.Email] = emailError;
        if (string.IsNullOrEmpty(request.Password))
            errors[AccountFields.Password] = AccountFields.SignInPasswordRequired;
        if (errors.Count > 0)
            return FieldErrors(errors);

        var result = await _accounts.SignIn(request.Email, request.Password);
        return result.Status == ResultsFromSignIn.SignedIn
            ? Ok(ToResponse(result.Token!))
            : Refused(result.Status); // Failed 400, LockedOut 409, AccountUnavailable 403
    }

    // Signs the student out on every device: the account's new security stamp ends every token it has.
    [HttpPost("logout")]
    [Authorize]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Logout()
    {
        await _accounts.SignOut(User);
        return NoContent();
    }

    private static SignInResponse ToResponse(AccessToken token) => new() { Token = token.Token, ExpiresUtc = token.ExpiresUtc };
}
