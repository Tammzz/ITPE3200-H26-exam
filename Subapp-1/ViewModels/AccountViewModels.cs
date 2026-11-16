using Microsoft.AspNetCore.Mvc.Rendering;
using RoomBooking.Helpers;

namespace RoomBooking.ViewModels;

/* Models for the account and profile views (Figma Account / … masters).
Banner is the one-sentence feedback at the top of the white card. ReturnUrl is a local address that has
already passed Url.IsLocalUrl, or null, so a view can put it in a link or a hidden field as it is. */

public class LoginViewModel
{
    public LoginInput Input { get; init; } = new();
    public BannerModel? Banner { get; init; }
    public string? ReturnUrl { get; init; }
}

public class RegisterViewModel
{
    public RegisterInput Input { get; init; } = new();
    public BannerModel? Banner { get; init; }
    public string? ReturnUrl { get; init; }

    // The email already belongs to an account, so a Sign in link follows the Email field.
    public bool EmailRegistered { get; init; }

    // The empty form shows "Select programme" and "Select year" until the student picks one.
    public IReadOnlyList<SelectListItem> ProgrammeOptions { get; } = AccountFormOptions.Programmes("Select programme");
    public IReadOnlyList<SelectListItem> YearOptions { get; } = AccountFormOptions.Years("Select year");
}

// My profile, read only. The page can open with the Delete account dialog, a toast or an error banner.
public class ProfileViewModel
{
    public required string Name { get; init; }
    public required string Email { get; init; }
    public required string Programme { get; init; }
    public required string GraduationYear { get; init; }

    public string? Toast { get; init; }
    public BannerModel? Banner { get; init; }
    public MessagePanelModel? DeleteDialog { get; init; }
    public string? KeepHref { get; init; }
}

public class ProfileEditViewModel
{
    public ProfileInput Input { get; init; } = new();

    // Email belongs to the Identity account and is shown read only.
    public required string Email { get; init; }
    public BannerModel? Banner { get; init; }

    // A saved profile always has a programme, so only the year has a blank option ("Not provided").
    public IReadOnlyList<SelectListItem> ProgrammeOptions { get; } = AccountFormOptions.Programmes(blank: null);
    public IReadOnlyList<SelectListItem> YearOptions { get; } = AccountFormOptions.Years("Not provided");
}

public class PasswordChangeViewModel
{
    public PasswordChangeInput Input { get; init; } = new();
    public BannerModel? Banner { get; init; }
}

// The dropdown options for the registration and profile forms, built from the shared profile options.
public static class AccountFormOptions
{
    // The value is the stored label. The text is the label the account pages show ("Bachelor in IT (BIT)").
    public static IReadOnlyList<SelectListItem> Programmes(string? blank) =>
        WithBlank(blank, StudentProfileOptions.Programmes.Select(p => new SelectListItem(StudentProfileOptions.DisplayLabel(p), p)));

    public static IReadOnlyList<SelectListItem> Years(string blank) =>
        WithBlank(blank, StudentProfileOptions.GraduationYears.Select(y => new SelectListItem(y.ToString(), y.ToString())));

    private static IReadOnlyList<SelectListItem> WithBlank(string? blank, IEnumerable<SelectListItem> options) =>
        (blank == null ? options : options.Prepend(new SelectListItem(blank, ""))).ToList();
}
