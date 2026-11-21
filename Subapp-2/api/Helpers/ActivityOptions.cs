namespace RoomBooking.Helpers;

//The activity labels from D04. The programme names are the same constants registration uses,
//so a student's programme and an activity's programme never drift apart.
public static class ActivityOptions
{
    public record Course(string Code, string Name, string Programme);

    public static IReadOnlyList<string> Programmes => StudentProfileOptions.Programmes;

    public static readonly IReadOnlyList<Course> Courses =
    [
        new("IT2100", "Database Systems", StudentProfileOptions.BachelorInIT),
        new("IT2200", "Web Applications", StudentProfileOptions.BachelorInIT),
        new("IT2300", "Information Security", StudentProfileOptions.BachelorInIT),
        new("NUR5100", "Evidence-Based Nursing", StudentProfileOptions.Nursing),
        new("NUR5200", "Clinical Assessment", StudentProfileOptions.Nursing),
        new("NUR5300", "Pharmacology and Patient Safety", StudentProfileOptions.Nursing),
        new("AST2100", "Origins of Life", StudentProfileOptions.Astrobiology),
        new("AST2200", "Planetary Habitability", StudentProfileOptions.Astrobiology),
        new("AST2300", "Life in Extreme Environments", StudentProfileOptions.Astrobiology),
    ];

    //The courses to list once a programme is chosen (D15).
    public static IEnumerable<Course> CoursesFor(string? programme) => Courses.Where(c => c.Programme == programme);

    //Valid: no labels, a known programme alone, or a known programme with one of its own courses. A course needs its programme.
    public static bool IsValid(string? programme, string? courseCode) =>
        programme == null
            ? courseCode == null
            : Programmes.Contains(programme) && (courseCode == null || Courses.Any(c => c.Code == courseCode && c.Programme == programme));
}
