namespace RoomBooking.DTOs;

// GET /api/options/profile: the lists the registration and profile forms offer.
public class ProfileOptionsResponse
{
    public required IReadOnlyList<OptionItem> Programmes { get; set; }
    public required IReadOnlyList<int> GraduationYears { get; set; }
}

// One choice in a list. The form shows Label and sends Value.
public class OptionItem
{
    public required string Value { get; set; }
    public required string Label { get; set; }
}

// GET /api/options/rooms: Book a room's starting point and lists.
public class RoomOptionsResponse
{
    public required DateOnly Today { get; set; }
    public required TimeSelection DefaultSelection { get; set; }
    public required int DateOptionDays { get; set; }
    public required IReadOnlyList<TimeOnly> StartTimes { get; set; }
    public required IReadOnlyList<TimeOnly> EndTimes { get; set; }
    public required IReadOnlyList<int> MinimumSeats { get; set; }
    public required IReadOnlyList<string> Equipment { get; set; }
}

// A campus date with a start and end time, such as Book a room's first selection.
public class TimeSelection
{
    public required DateOnly Date { get; set; }
    public required TimeOnly Start { get; set; }
    public required TimeOnly End { get; set; }
}

// GET /api/options/locations: every campus with its buildings and their floors.
public class LocationOptionsResponse
{
    public required IReadOnlyList<CampusOption> Campuses { get; set; }
}

public class CampusOption
{
    public required string Name { get; set; }
    public required IReadOnlyList<BuildingOption> Buildings { get; set; }
}

public class BuildingOption
{
    public required string Name { get; set; }
    public required IReadOnlyList<int> Floors { get; set; }
}

// GET /api/options/activities: Join a room's first window, and the programmes with their courses.
public class ActivityOptionsResponse
{
    public required TimeSelection DefaultWindow { get; set; }
    public required IReadOnlyList<ProgrammeOption> Programmes { get; set; }
}

// A programme as the forms offer it, with its own courses. The form shows Label and sends Value.
public class ProgrammeOption
{
    public required string Value { get; set; }
    public required string Label { get; set; }
    public required IReadOnlyList<CourseOption> Courses { get; set; }
}

public class CourseOption
{
    public required string Code { get; set; }
    public required string Name { get; set; }
}
