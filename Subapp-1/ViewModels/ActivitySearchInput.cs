using System.ComponentModel.DataAnnotations;

namespace RoomBooking.ViewModels;

/* The Join a room search, bound from the query string (GET /Activities and GET /Activities/Filters), so every
   search has its own address. Date and times are campus time (Europe/Oslo); the controller converts them to UTC.
   ActivitySearchBuilder.ApplyDefaults fills in a missing date or time before the page is built.
   The room filters are the same as on Book a room. Programme and course describe the activity, not the organiser. */
public class ActivitySearchInput : RoomFilterInput
{
    public DateOnly? Date { get; set; }
    public TimeOnly? Start { get; set; }
    public TimeOnly? End { get; set; }

    [Display(Name = "Activity programme")]
    public string? Programme { get; set; } // A programme name as stored. Null means any programme.

    [Display(Name = "Activity course")]
    public string? Course { get; set; } // A course code ("NUR5100"). Null means any course.

    public string? Month { get; set; } // "yyyy-MM": the month the desktop calendar shows, as on Book a room. It never changes the search.

    // A copy to build a link from: the link changes one value and keeps the rest of the search.
    public ActivitySearchInput Copy()
    {
        var copy = (ActivitySearchInput)MemberwiseClone();
        copy.Equipment = [.. Equipment];
        return copy;
    }
}
