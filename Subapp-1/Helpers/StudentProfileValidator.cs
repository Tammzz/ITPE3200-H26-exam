using RoomBooking.Service;

namespace RoomBooking.Helpers;

public static class StudentProfileValidator
{
    public const int MaxNameLength = 200;

    // The messages, shared with the input annotations that check the same fields in the browser.
    public const string NameRequired = "Enter your name.";
    public const string NameTooLong = "Use 200 characters or fewer.";
    public const string ProgrammeRequired = "Choose your programme."; // Same wording as the adopted registration design.

    // Trimming and programme mapping happen before validation, so stored values use the agreed labels.
    public static StudentProfileInput Normalise(StudentProfileInput profile) => profile with
    {
        Name = profile.Name?.Trim(),
        Programme = StudentProfileOptions.NormaliseProgramme(profile.Programme)
    };

    /* The field keys match the input, so MVC shows each error beside its field.
    The method runs without saving data, so registration and profile editing share the same rules. */
    public static Dictionary<string, string> Validate(StudentProfileInput profile)
    {
        var errors = new Dictionary<string, string>();
        var name = profile.Name?.Trim();

        // A name is required and is limited after surrounding spaces are removed.
        if (string.IsNullOrWhiteSpace(name))
            errors[nameof(profile.Name)] = NameRequired;
        else if (name.Length > MaxNameLength)
            errors[nameof(profile.Name)] = NameTooLong;

        // Programme values must resolve to one of the shared options.
        if (StudentProfileOptions.NormaliseProgramme(profile.Programme) == null)
            errors[nameof(profile.Programme)] = ProgrammeRequired;

        // A supplied graduation year must be one of the allowed years, null remains valid.
        if (profile.GraduationYear is int year && !StudentProfileOptions.GraduationYears.Contains(year))
            errors[nameof(profile.GraduationYear)] = "Choose 2027, 2028 or 2029, or leave this blank.";

        return errors;
    }
}
