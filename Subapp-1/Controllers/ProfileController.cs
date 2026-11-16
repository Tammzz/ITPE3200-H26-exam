using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using RoomBooking.Helpers;
using RoomBooking.Service;
using RoomBooking.ViewModels;

namespace RoomBooking.Controllers;

/* My profile, Edit profile, Change password and Delete account (Figma Account / … masters).
Every action needs sign-in. The account comes from the sign-in cookie, never from a form, so a student can only
read and change their own profile. The services check and save; this controller maps their results to the
designed states. */
[Authorize]
public class ProfileController : Controller
{
    private const string ToastKey = "Toast";
    private const string DeleteBlockedKey = "DeleteBlocked";

    private readonly IStudentProfileService _profiles;
    private readonly IAccountService _accounts;
    private readonly UserManager<IdentityUser> _users;
    private readonly ILogger<ProfileController> _logger;

    public ProfileController(IStudentProfileService profiles, IAccountService accounts, UserManager<IdentityUser> users,
        ILogger<ProfileController> logger)
    {
        _profiles = profiles;
        _accounts = accounts;
        _users = users;
        _logger = logger;
    }

    // My profile. Shows the "saved" toast after Edit profile, or a deletion blocker after Delete account.
    [HttpGet]
    public Task<IActionResult> Index() => ProfilePage(deleteDialog: false);

    // Delete account confirmation: My profile with the "Delete your account?" dialog over it. Like Delete booking,
    // it has its own address, so it works without JavaScript and the browser's Back closes it. Nothing is deleted here.
    [HttpGet]
    public Task<IActionResult> Delete() => ProfilePage(deleteDialog: true);

    /* Delete account in the dialog. The service checks the blockers inside its transaction, so a check-in saved at
       the same moment cannot slip past. Exceptions are not caught: any failure rolls the whole deletion back and
       reaches the error page. */
    [HttpPost, ActionName(nameof(Delete)), ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed()
    {
        var result = await _profiles.TryDeleteProfile(UserId, DateTime.UtcNow);
        switch (result)
        {
            case ResultsFromProfileDeletion.Deleted:
                // Ends this session. Other devices are signed out on their next request, because the account is gone.
                await _accounts.SignOut(User);
                TempData[AccountController.SignInNoticeKey] = AccountMessages.AccountDeleted;
                return RedirectToAction("Login", "Account");
            case ResultsFromProfileDeletion.CheckedIn:
            case ResultsFromProfileDeletion.OrganisesUnfinishedBooking:
                // Nothing changed. My profile shows the reason (Post/Redirect/Get, so a reload does not post again).
                TempData[DeleteBlockedKey] = result.ToString();
                return RedirectToAction(nameof(Index));
            case ResultsFromProfileDeletion.ProfileNotFound:
                return await MissingProfile();
            default:
                throw new InvalidOperationException("Unexpected profile deletion result.");
        }
    }

    [HttpGet]
    public async Task<IActionResult> Edit()
    {
        var profile = await _profiles.GetProfile(UserId);
        if (profile == null) return await MissingProfile();

        return View(new ProfileEditViewModel
        {
            Email = profile.Email,
            Input = new ProfileInput { Name = profile.Name, Programme = profile.Programme, GraduationYear = profile.GraduationYear }
        });
    }

    /* Save changes, or Clear year. Clear year only empties the year on the form ("Not provided"); nothing is saved
       until Save changes, and Cancel leaves the profile as it was. */
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit([Bind(Prefix = "Input")] ProfileInput input, string? command)
    {
        var profile = await _profiles.GetProfile(UserId);
        if (profile == null) return await MissingProfile();

        // As on registration, a year that does not bind (a changed request) counts as one outside the list.
        var year = HasBindingError(nameof(input.GraduationYear)) ? 0 : input.GraduationYear;
        ModelState.Clear();

        if (command == "clear-year")
        {
            input.GraduationYear = null;
            return View(new ProfileEditViewModel { Email = profile.Email, Input = input });
        }

        var result = await _profiles.UpdateProfile(UserId, new StudentProfileInput(input.Name, input.Programme, year));
        switch (result.Status)
        {
            case ResultsFromProfileUpdate.Saved:
                TempData[ToastKey] = AccountMessages.ProfileSaved;
                return RedirectToAction(nameof(Index));
            case ResultsFromProfileUpdate.ProfileNotFound:
                return await MissingProfile();
        }

        // InvalidProfile: nothing was saved. Each message goes beside its field and the entries stay.
        foreach (var (field, error) in result.FieldErrors ?? new Dictionary<string, string>())
        {
            ModelState.AddModelError("Input." + field, error);
        }
        input.GraduationYear = year == 0 ? null : year;
        return View(new ProfileEditViewModel
        {
            Email = profile.Email,
            Input = input,
            Banner = new BannerModel(BannerType.Error, AccountMessages.ProfileNotSaved)
        });
    }

    [HttpGet]
    public IActionResult ChangePassword() => View(new PasswordChangeViewModel());

    /* Change password. On success Identity changes the security stamp, which signs the account out everywhere,
       this browser included, so Sign in opens with "Password changed. Sign in again." */
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> ChangePassword([Bind(Prefix = "Input")] PasswordChangeInput input)
    {
        var result = await _accounts.ChangePassword(User, input.CurrentPassword, input.NewPassword);
        switch (result.Status)
        {
            case ResultsFromPasswordChange.Changed:
                TempData[AccountController.SignInNoticeKey] = AccountMessages.PasswordChanged;
                return RedirectToAction("Login", "Account");
            case ResultsFromPasswordChange.AccountNotFound:
                return await MissingProfile();
            case ResultsFromPasswordChange.Failed:
                // An unexpected Identity error. Nothing changed; the error page offers Try again.
                throw new InvalidOperationException("Identity refused the password change.");
        }

        // WrongCurrentPassword or InvalidFields. Both password boxes are left empty, as passwords are never sent back.
        ModelState.Clear();
        var errors = result.FieldErrors ?? new Dictionary<string, string>();
        foreach (var (field, error) in errors)
        {
            ModelState.AddModelError("Input." + field, error);
        }
        var banner = result.Status == ResultsFromPasswordChange.WrongCurrentPassword
            ? AccountMessages.WrongCurrentPassword
            : AccountMessages.PasswordChangeBanner(errors);
        return View(new PasswordChangeViewModel { Banner = new BannerModel(BannerType.Error, banner) });
    }

    // My profile, with or without the Delete account dialog.
    private async Task<IActionResult> ProfilePage(bool deleteDialog)
    {
        var profile = await _profiles.GetProfile(UserId);
        if (profile == null) return await MissingProfile();

        // Keep account and Escape return to the Delete account button, where the student was.
        var keepHref = Url.Action(nameof(Index)) + "#delete-account";
        var dialog = !deleteDialog ? null
            : new MessagePanelModel(MessagePanelType.Dialog, "Delete your account?",
                "You leave the bookings you’ve joined, and your pending invitations are removed. Past bookings and chat messages stay, shown as Deleted user.")
            {
                TitleId = "delete-dialog-title",
                FocusTitle = true,
                Details = ["You’ll be signed out on every device. You can’t undo this."],
                PrimaryAction = new MessageActionModel("Delete account", Url.Action(nameof(Delete))!, IsPost: true),
                SecondaryAction = new MessageActionModel("Keep account", keepHref)
            };

        // The toast and the blocker are read once. Under the dialog they are left unread, as on Booking details.
        string? toast = null;
        BannerModel? banner = null;
        if (!deleteDialog)
        {
            toast = TempData[ToastKey] as string;
            banner = (TempData[DeleteBlockedKey] as string) switch
            {
                nameof(ResultsFromProfileDeletion.CheckedIn) => BlockedBanner(AccountMessages.DeleteBlockedCheckedIn),
                nameof(ResultsFromProfileDeletion.OrganisesUnfinishedBooking) => BlockedBanner(AccountMessages.DeleteBlockedOrganiser),
                _ => null
            };
        }

        return View("Index", new ProfileViewModel
        {
            Name = profile.Name,
            Email = profile.Email,
            Programme = StudentProfileOptions.DisplayLabel(profile.Programme),
            GraduationYear = profile.GraduationYear?.ToString() ?? "Not provided",
            Toast = toast,
            Banner = banner,
            DeleteDialog = dialog,
            KeepHref = dialog == null ? null : keepHref
        });
    }

    private BannerModel BlockedBanner(string message) => new(BannerType.Error, message)
    {
        LinkText = AccountMessages.MyBookings,
        LinkHref = Url.Action("Index", "Bookings")
    };

    /* The signed-in account has no Student profile. The session check normally catches this first, so it only
       happens when the profile disappears during a request. Sign out, log the broken link and explain. */
    private async Task<IActionResult> MissingProfile()
    {
        _logger.LogError("[ProfileController] Account {UserId} has no Student profile. The request was signed out.", UserId);
        await _accounts.SignOut(User);
        return RedirectToAction("Unavailable", "Account");
    }

    // [Authorize] guarantees a signed-in account, so the ID is always there.
    private string UserId => _users.GetUserId(User)!;

    private bool HasBindingError(string field) =>
        ModelState.TryGetValue("Input." + field, out var entry) && entry.Errors.Count > 0;
}
