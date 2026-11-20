namespace RoomBooking.Helpers;

/* Registration and profile editing use these shared options.
The stored labels also match the activity programme list. */
public static class StudentProfileOptions
{
    public const string BachelorInIT = "Bachelor in IT";
    public const string Nursing = "MSc in Nursing";
    public const string Astrobiology = "BSc in Astrobiology";

    public static readonly IReadOnlyList<string> Programmes = Array.AsReadOnly(new[]
    {
        BachelorInIT, Nursing, Astrobiology
    });

    public static readonly IReadOnlyList<int> GraduationYears = Array.AsReadOnly(new[] { 2027, 2028, 2029 });

    /* The label the account pages show for a stored programme, with the short form students know.
    The forms post the stored label, so the short forms never reach the database. */
    public static string DisplayLabel(string programme) => programme switch
    {
        BachelorInIT => "Bachelor in IT (BIT)",
        Nursing => "MSc in Nursing (MSN)",
        _ => programme
    };

    // These input variants represent the same stored programme labels in demo data and the design.
    public static string? NormaliseProgramme(string? programme) => programme?.Trim() switch
    {
        BachelorInIT or "Bachelor in IT (BIT)" or "BIT" => BachelorInIT,
        Nursing or "MSc in Nursing (MSN)" => Nursing,
        Astrobiology => Astrobiology,
        _ => null
    };
}
