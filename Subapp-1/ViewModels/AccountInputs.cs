using System.ComponentModel.DataAnnotations;
using RoomBooking.Helpers;
using RoomBooking.Service;

namespace RoomBooking.ViewModels;

/* Form inputs for the account and profile pages. Only the fields a student types are bound:
the account and Student IDs always come from the sign-in cookie, never from a form.
The property names match the field keys in AccountFields and StudentProfileValidator, so each error the
services return goes beside its own field.
The annotations hold the rules with a fixed limit, with the same messages as AccountFields and
StudentProfileValidator, so the browser checks them before the form is sent (data-val-* attributes from the
field template). The controllers clear the model state and run the shared checks on the server, which stay the
authority: a taken email, a common password or a wrong password can only be checked there. */

public class LoginInput
{
    [Display(Name = "Email")]
    [Required(ErrorMessage = AccountFields.EmailRequired)]
    [StringLength(256, ErrorMessage = AccountFields.EmailInvalid)]
    [EmailAddress(ErrorMessage = AccountFields.EmailInvalid)]
    public string? Email { get; set; }

    [Display(Name = "Password")]
    [Required(ErrorMessage = AccountFields.SignInPasswordRequired)]
    public string? Password { get; set; }
}

public class RegisterInput
{
    [Display(Name = "Name")]
    [Required(ErrorMessage = StudentProfileValidator.NameRequired)]
    [StringLength(StudentProfileValidator.MaxNameLength, ErrorMessage = StudentProfileValidator.NameTooLong)]
    public string? Name { get; set; }

    [Display(Name = "Email")]
    [Required(ErrorMessage = AccountFields.EmailRequired)]
    [StringLength(256, ErrorMessage = AccountFields.EmailInvalid)]
    [EmailAddress(ErrorMessage = AccountFields.EmailInvalid)]
    public string? Email { get; set; }

    [Display(Name = "Password (15–128 characters)")]
    [Required(ErrorMessage = AccountFields.PasswordRequired)]
    [StringLength(128, MinimumLength = 15, ErrorMessage = AccountFields.PasswordLength)]
    public string? Password { get; set; }

    [Display(Name = "Study programme")]
    [Required(ErrorMessage = StudentProfileValidator.ProgrammeRequired)]
    public string? Programme { get; set; }

    // A select of the allowed years, so the browser has nothing to check. The server checks the value.
    [Display(Name = "Graduation year (optional)")]
    public int? GraduationYear { get; set; }
}

public class ProfileInput
{
    [Display(Name = "Name")]
    [Required(ErrorMessage = StudentProfileValidator.NameRequired)]
    [StringLength(StudentProfileValidator.MaxNameLength, ErrorMessage = StudentProfileValidator.NameTooLong)]
    public string? Name { get; set; }

    [Display(Name = "Study programme")]
    [Required(ErrorMessage = StudentProfileValidator.ProgrammeRequired)]
    public string? Programme { get; set; }

    [Display(Name = "Graduation year (optional)")]
    public int? GraduationYear { get; set; }
}

public class PasswordChangeInput
{
    [Display(Name = "Current password")]
    [Required(ErrorMessage = AccountFields.CurrentPasswordRequired)]
    public string? CurrentPassword { get; set; }

    [Display(Name = "New password (15–128 characters)")]
    [Required(ErrorMessage = AccountFields.NewPasswordRequired)]
    [StringLength(128, MinimumLength = 15, ErrorMessage = AccountFields.PasswordLength)]
    public string? NewPassword { get; set; }
}
