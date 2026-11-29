using System.Globalization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.AspNetCore.WebUtilities;
using RoomBooking.DAL;
using RoomBooking.Helpers;
using RoomBooking.Models;
using RoomBooking.Service;
using RoomBooking.ViewModels;

namespace RoomBooking.Controllers;

/* Sign in, Create your account, Sign out and the account status pages (Figma Account / … masters).
IAccountService does the work. This controller maps its results to the designed states, and keeps the
typed entries (never a password) when a form is shown again.
A return URL is followed only when Url.IsLocalUrl accepts it, so a link can never send a student to another site
after signing in. Without one, sign-in and registration open the Dashboard. */
public class AccountController : Controller
{
    // The sign-in page's information banner after a password change or an account deletion (Post/Redirect/Get).
    public const string SignInNoticeKey = "SignInNotice";

    private readonly IAccountService _accounts;
    private readonly IRoomRepository _rooms; // The room name for the kept booking selection.

    public AccountController(IAccountService accounts, IRoomRepository rooms)
    {
        _accounts = accounts;
        _rooms = rooms;
    }

    [HttpGet]
    public async Task<IActionResult> Login(string? returnUrl)
    {
        // A signed-in student has nothing to do here.
        if (User.Identity?.IsAuthenticated == true) return ReturnOrDashboard(returnUrl);

        // A notice after a password change or deletion comes first; otherwise the room and time being kept, if any.
        var notice = TempData[SignInNoticeKey] as string ?? await SelectionNotice(returnUrl, "Sign in");
        return View(new LoginViewModel
        {
            ReturnUrl = SafeReturnUrl(returnUrl),
            Banner = notice == null ? null : new BannerModel(BannerType.Information, notice)
        });
    }

    // Three posts per IP address a minute (AccountRateLimits). The fourth gets 429, and HomeController.StatusPage
    // shows this form again with the limit banner.
    [HttpPost, ValidateAntiForgeryToken, EnableRateLimiting(AccountRateLimits.SignIn)]
    public async Task<IActionResult> Login([Bind(Prefix = "Input")] LoginInput input, string? returnUrl)
    {
        /* Format problems first: an empty field or an email that is not a valid address gets its message beside the
           field, with the same email rule as registration. These say nothing about which accounts exist, and the
           account is not looked up, so they never count towards the lockout.
           The annotations on LoginInput repeat these rules for the browser. Their errors are cleared here, so the
           shared checks below are the only ones the page shows and no field gets its message twice. */
        ModelState.Clear();
        var errors = new Dictionary<string, string>();
        if (AccountFields.EmailFormatError(input.Email?.Trim() ?? "") is string emailError)
            errors[AccountFields.Email] = emailError;
        if (string.IsNullOrEmpty(input.Password))
            errors[AccountFields.Password] = AccountFields.SignInPasswordRequired;
        if (errors.Count > 0)
        {
            foreach (var (field, error) in errors)
            {
                ModelState.AddModelError("Input." + field, error);
            }
            return View(new LoginViewModel
            {
                Input = new LoginInput { Email = input.Email },
                ReturnUrl = SafeReturnUrl(returnUrl),
                Banner = new BannerModel(BannerType.Error, AccountMessages.SignInFieldsBanner(errors))
            });
        }

        var result = await _accounts.SignIn(input.Email, input.Password);
        switch (result)
        {
            case ResultsFromSignIn.SignedIn:
                return ReturnOrDashboard(returnUrl);
            case ResultsFromSignIn.AccountUnavailable:
                // The account has no Student profile. The service has logged it and did not sign in.
                return RedirectToAction(nameof(Unavailable));
        }

        // Failed and LockedOut: the email stays and the password is cleared. Failed never says which part was wrong.
        var message = result == ResultsFromSignIn.LockedOut ? AccountMessages.SignInLocked : AccountMessages.SignInFailed;
        return View(new LoginViewModel
        {
            Input = new LoginInput { Email = input.Email },
            ReturnUrl = SafeReturnUrl(returnUrl),
            Banner = new BannerModel(BannerType.Error, message)
        });
    }

    [HttpGet]
    public async Task<IActionResult> Register(string? returnUrl)
    {
        if (User.Identity?.IsAuthenticated == true) return ReturnOrDashboard(returnUrl);
        var notice = await SelectionNotice(returnUrl, "Create your account");
        return View(new RegisterViewModel
        {
            ReturnUrl = SafeReturnUrl(returnUrl),
            Banner = notice == null ? null : new BannerModel(BannerType.Information, notice)
        });
    }

    [HttpPost, ValidateAntiForgeryToken, EnableRateLimiting(AccountRateLimits.Register)]
    public async Task<IActionResult> Register([Bind(Prefix = "Input")] RegisterInput input, string? returnUrl)
    {
        /* The year comes from a dropdown, so it only fails to bind when the request was changed by hand.
           Such a year counts as one outside the list, so the shared validator refuses it with its own message. */
        var year = HasBindingError(nameof(input.GraduationYear)) ? 0 : input.GraduationYear;
        ModelState.Clear();

        var result = await _accounts.Register(input.Email, input.Password,
            new StudentProfileInput(input.Name, input.Programme, year));

        if (result.Status == ResultsFromRegistration.Registered)
        {
            // Signed in. A booking selection continues where the student left it; otherwise the Dashboard says so.
            if (SafeReturnUrl(returnUrl) is string target) return LocalRedirect(target);
            TempData[HomeController.RegisteredKey] = true;
            return RedirectToAction("Index", "Home");
        }

        // InvalidFields: each message beside its field. Failed: nothing was saved, so the same entries can be sent again.
        var errors = result.FieldErrors ?? new Dictionary<string, string>();
        foreach (var (field, error) in errors)
        {
            ModelState.AddModelError("Input." + field, error);
        }
        var banner = result.Status == ResultsFromRegistration.Failed
            ? AccountMessages.RegistrationFailed
            : AccountMessages.RegistrationBanner(errors, result.EmailAlreadyRegistered);

        input.Password = null;
        input.GraduationYear = year == 0 ? null : year;
        return View(new RegisterViewModel
        {
            Input = input,
            ReturnUrl = SafeReturnUrl(returnUrl),
            EmailRegistered = result.EmailAlreadyRegistered,
            Banner = new BannerModel(BannerType.Error, banner)
        });
    }

    /* Sign out, from the menu and My profile. A form post with the antiforgery token, so another site cannot sign
       a student out with a link. The service changes the security stamp first, which ends the account's other
       sessions too. Then Book a room opens, which guests can use. */
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        if (User.Identity?.IsAuthenticated == true) await _accounts.SignOut(User);
        return RedirectToAction("Index", "Rooms");
    }

    // Where the cookie middleware sends a signed-in student who may not open a page. 403, so it is not cached as a success.
    [HttpGet]
    public IActionResult AccessDenied()
    {
        Response.StatusCode = StatusCodes.Status403Forbidden;
        return View("AccessDenied");
    }

    // The account has no Student profile, or it disappeared during a request. The student is already signed out.
    [HttpGet]
    public IActionResult Unavailable() => View();

    private string? SafeReturnUrl(string? returnUrl) => Url.IsLocalUrl(returnUrl) ? returnUrl : null;

    /* "Sign in to continue with A-204, Thu, 1 Oct 2026 14:00–16:00. Nothing is reserved yet." (Figma Account /
       booking-signin and booking-register). Shown when the return URL is Add booking details with a room, date and
       times, which is where Sign in to book room sends a guest. Any other return URL, or one whose values are not
       a known room and readable times, shows no banner. The booking form checks the values again either way. */
    private async Task<string?> SelectionNotice(string? returnUrl, string action)
    {
        if (SafeReturnUrl(returnUrl) is not string target) return null;
        var queryStart = target.IndexOf('?');
        var path = queryStart < 0 ? target : target[..queryStart];
        if (queryStart < 0 || !path.Equals("/Bookings/Create", StringComparison.OrdinalIgnoreCase)) return null;

        var query = QueryHelpers.ParseQuery(target[queryStart..]);
        string Value(string name) => query.TryGetValue(name, out var values) ? values.ToString() : "";
        if (!int.TryParse(Value("roomId"), NumberStyles.None, CultureInfo.InvariantCulture, out var roomId)
            || !DateOnly.TryParseExact(Value("date"), "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var date)
            || !TimeOnly.TryParseExact(Value("start"), "HH:mm", CultureInfo.InvariantCulture, DateTimeStyles.None, out var start)
            || !TimeOnly.TryParseExact(Value("end"), "HH:mm", CultureInfo.InvariantCulture, DateTimeStyles.None, out var end))
            return null;
        if (await _rooms.GetById(roomId) is not Room room) return null;

        var day = date.ToDateTime(TimeOnly.MinValue);
        return $"{action} to continue with {room.Name}, {BookingDisplay.DateText(day)} "
            + $"{BookingDisplay.TimeRangeText(date.ToDateTime(start), date.ToDateTime(end))}. Nothing is reserved yet.";
    }

    private IActionResult ReturnOrDashboard(string? returnUrl) =>
        SafeReturnUrl(returnUrl) is string target ? LocalRedirect(target) : RedirectToAction("Index", "Home");

    private bool HasBindingError(string field) =>
        ModelState.TryGetValue("Input." + field, out var entry) && entry.Errors.Count > 0;
}
