using System.ComponentModel.DataAnnotations;

namespace RoomBooking.ViewModels;

/* Form inputs for the account and profile pages. Only the fields a student types are bound:
the account and Student IDs always come from the sign-in cookie, never from a form.
The property names match the field keys in AccountFields and StudentProfileValidator, so each error the
services return goes beside its own field. The rules themselves live in the services, not in annotations here. */

public class LoginInput
{
    [Display(Name = "Email")]
    public string? Email { get; set; }

    [Display(Name = "Password")]
    public string? Password { get; set; }
}

public class RegisterInput
{
    [Display(Name = "Name")]
    public string? Name { get; set; }

    [Display(Name = "Email")]
    public string? Email { get; set; }

    [Display(Name = "Password (15–128 characters)")]
    public string? Password { get; set; }

    [Display(Name = "Study programme")]
    public string? Programme { get; set; }

    [Display(Name = "Graduation year (optional)")]
    public int? GraduationYear { get; set; }
}

public class ProfileInput
{
    [Display(Name = "Name")]
    public string? Name { get; set; }

    [Display(Name = "Study programme")]
    public string? Programme { get; set; }

    [Display(Name = "Graduation year (optional)")]
    public int? GraduationYear { get; set; }
}

public class PasswordChangeInput
{
    [Display(Name = "Current password")]
    public string? CurrentPassword { get; set; }

    [Display(Name = "New password (15–128 characters)")]
    public string? NewPassword { get; set; }
}
