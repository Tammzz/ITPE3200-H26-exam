using Microsoft.AspNetCore.Mvc.Rendering;
using RoomBooking.DAL;
using RoomBooking.Service;
using RoomBooking.ViewModels;

namespace RoomBooking.Helpers;

// The Join a room rules that need no database: the default date and times, clean-up of the address values,
// the address fields for links, the dropdown options and the activity cards. ActivitiesController calls these.
public static class ActivitySearchBuilder
{
    // The query string names of the filters, as opposed to the date, times and calendar month.
    public static readonly string[] FilterNames = ["campus", "building", "floor", "minSeats", "equipment", "programme", "course"];

    /* Makes the search usable. After this call Date, Start and End are always set.
       - Date: today when it is missing, unreadable or in the past.
       - Start: today, the current half hour (14:10 gives 14:00, so a session that is running is still found);
         another day, opening time. Never before opening or after the last start time.
       - End: closing time (22:00), so the search shows everything still to come that day.
       A start or end that is not on the 30-minute lists is replaced the same way. End before Start is kept:
       the page shows the field message and no results. */
    public static void ApplyDefaults(ActivitySearchInput input, DateTime campusNow)
    {
        var today = DateOnly.FromDateTime(campusNow);
        input.Date = BookingTimeOptions.Readable(input.Date) is DateOnly date && date >= today ? date : today;

        if (input.Start is not TimeOnly start || !BookingTimeOptions.StartTimes.Contains(start))
        {
            input.Start = input.Date == today ? CurrentHalfHour(campusNow) : BookingTimeOptions.Opening;
        }
        if (input.End is not TimeOnly end || !BookingTimeOptions.EndTimes.Contains(end))
        {
            input.End = BookingTimeOptions.Closing;
        }

        RoomSearchBuilder.CleanFilters(input);

        // Labels: a known programme, and a known course. A course from another programme than the chosen one is dropped.
        input.Programme = ActivityOptions.Programmes.Contains(input.Programme ?? "") ? input.Programme : null;
        var course = ActivityOptions.Courses.FirstOrDefault(c => c.Code == input.Course);
        input.Course = course != null && (input.Programme == null || course.Programme == input.Programme) ? course.Code : null;

        var shown = RoomSearchBuilder.ShownMonth(input.Month, input.Date, today);
        input.Month = RoomSearchBuilder.SameMonth(shown, input.Date.Value) ? null : RoomSearchBuilder.MonthValue(shown);
    }

    // The half hour that is running now, between opening and the last start time.
    private static TimeOnly CurrentHalfHour(DateTime campusNow)
    {
        var now = TimeOnly.FromDateTime(campusNow);
        var halfHour = new TimeOnly(now.Hour, now.Minute < 30 ? 0 : 30);
        if (halfHour < BookingTimeOptions.Opening) return BookingTimeOptions.Opening;
        var lastStart = BookingTimeOptions.StartTimes[^1];
        return halfHour > lastStart ? lastStart : halfHour;
    }

    // The search in the form the discovery service takes, with the campus date and times converted to UTC.
    // False when a time does not exist on that date (inside a clock change), which the 08:00–22:00 options never reach.
    public static bool TryToSearch(ActivitySearchInput input, out ActivitySearch search)
    {
        search = new ActivitySearch
        {
            Campus = input.Campus,
            Building = input.Building,
            Floor = input.Floor,
            MinCapacity = input.MinSeats,
            Equipment = [.. input.Equipment],
            Programme = input.Programme,
            CourseCode = input.Course
        };
        if (!CampusTimeConversion.TryConvertToUtc(input.Date!.Value.ToDateTime(input.Start!.Value), out var startUtc)
            || !CampusTimeConversion.TryConvertToUtc(input.Date.Value.ToDateTime(input.End!.Value), out var endUtc)) return false;
        search.StartUtc = startUtc;
        search.EndUtc = endUtc;
        return true;
    }

    // Chosen filters, for "Filters (n)": one each for campus, building, floor, minimum seats, programme and course,
    // and one per equipment item.
    public static int ActiveFilterCount(ActivitySearchInput input) =>
        RoomSearchBuilder.ActiveFilterCount(new RoomSearchInput
        {
            Campus = input.Campus, Building = input.Building, Floor = input.Floor, MinSeats = input.MinSeats, Equipment = input.Equipment
        })
        + (input.Programme != null ? 1 : 0)
        + (input.Course != null ? 1 : 0);

    // The search as query string fields, in a fixed order, for links that keep it. Values that are not set are left out.
    public static List<KeyValuePair<string, string?>> Fields(ActivitySearchInput input)
    {
        var fields = new List<KeyValuePair<string, string?>>();
        void Add(string name, string? value)
        {
            if (value != null) fields.Add(new(name, value));
        }

        Add("date", input.Date is DateOnly date ? BookingTimeOptions.Value(date) : null);
        Add("start", input.Start is TimeOnly start ? BookingTimeOptions.Value(start) : null);
        Add("end", input.End is TimeOnly end ? BookingTimeOptions.Value(end) : null);
        Add("campus", input.Campus);
        Add("building", input.Building);
        Add("floor", input.Floor?.ToString());
        Add("minSeats", input.MinSeats?.ToString());
        foreach (var item in input.Equipment)
        {
            Add("equipment", item);
        }
        Add("programme", input.Programme);
        Add("course", input.Course);
        Add("month", input.Month);
        return fields;
    }

    // "Any programme", then the programme names as stored. The dropdown helper selects the current value.
    public static List<SelectListItem> ProgrammeOptions() =>
        ActivityOptions.Programmes.Select(p => new SelectListItem(p, p)).Prepend(new SelectListItem("Any programme", "")).ToList();

    /* "Any course", then every course grouped under its programme. site.js keeps only the chosen programme's group;
       with Any programme every course stays listed. A new list each time, because the dropdown helper marks the
       selected item on the list it is given. */
    public static List<SelectListItem> CourseOptions()
    {
        var groups = ActivityOptions.Programmes.ToDictionary(p => p, p => new SelectListGroup { Name = p });
        return ActivityOptions.Courses
            .Select(c => new SelectListItem(BookingDisplay.CourseText(c.Code), c.Code) { Group = groups[c.Programme] })
            .Prepend(new SelectListItem("Any course", ""))
            .ToList();
    }

    // "5/8 seats reserved" on the cards: members and unexpired invitations, the organiser once, against the room's seats.
    public static string SeatsReservedText(ActivityPreview preview) => $"{preview.SeatsReserved}/{preview.Capacity} seats reserved";

    // "4 seats available" on the preview, or "No seats available" when every seat is reserved.
    public static string SeatsAvailableText(ActivityPreview preview)
    {
        var free = Math.Max(0, preview.Capacity - preview.SeatsReserved);
        return free switch
        {
            0 => "No seats available",
            1 => "1 seat available",
            _ => $"{free} seats available"
        };
    }

    public static bool IsFull(ActivityPreview preview) => preview.SeatsReserved >= preview.Capacity;

    // An activity card (Figma Join a room / Activity card). isMember gives View booking, which opens the booking page;
    // everyone else gets View activity, which opens the preview.
    public static ActivityCardModel ToCard(ActivityPreview preview, string href, bool isMember)
    {
        var start = CampusTimeConversion.TryToConvertToCampusTime(preview.StartUtc);
        var end = CampusTimeConversion.TryToConvertToCampusTime(preview.EndUtc);
        return new ActivityCardModel(preview.BookingId, preview.Title,
            BookingDisplay.ActivityText(preview.ActivityProgramme, preview.CourseCode),
            preview.RoomName, preview.Campus,
            BookingDisplay.TimeRangeText(start, end), BookingDisplay.DateText(start),
            SeatsReservedText(preview), isMember ? "View booking" : "View activity", href);
    }

    /* The rows on the activity and invitation previews (Figma Join a room / preview): room, location, date and time,
       the programme and course when the activity has them, and the free seats. */
    public static InfoListModel PreviewRows(ActivityPreview preview)
    {
        var start = CampusTimeConversion.TryToConvertToCampusTime(preview.StartUtc);
        var end = CampusTimeConversion.TryToConvertToCampusTime(preview.EndUtc);
        var rows = new List<InfoRowModel>
        {
            new("room", $"Room {preview.RoomName}"),
            new("campus-and-area", $"{preview.Campus} · {preview.Building} · Floor {preview.Floor}"),
            new("date-and-time", $"{BookingDisplay.DateText(start)} · {BookingDisplay.TimeRangeText(start, end)}")
        };
        if (preview.ActivityProgramme != null) rows.Add(new("status-information", preview.ActivityProgramme));
        if (preview.CourseCode != null) rows.Add(new("status-information", BookingDisplay.CourseText(preview.CourseCode)));
        rows.Add(new("seat", SeatsAvailableText(preview)));
        return new InfoListModel(rows) { Title = preview.Title, HeadingLevel = 2 };
    }
}
