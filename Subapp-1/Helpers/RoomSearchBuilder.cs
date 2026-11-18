using System.Globalization;
using Microsoft.AspNetCore.Mvc.Rendering;
using RoomBooking.DAL;
using RoomBooking.Models;
using RoomBooking.ViewModels;

namespace RoomBooking.Helpers;

// The Book a room rules that need no database: default date and time, filter clean-up, the free check, paging
// and the mapping to the view models. RoomsController calls these, so the controller stays short and the rules
// can be unit tested on their own.
public static class RoomSearchBuilder
{
    // The Date dropdown lists today and the 13 days after it.
    private const int DateOptionDays = 14;

    // Desktop shows this many room columns per page (Figma Navigation / Room pager). A page with fewer rooms
    // still has this many columns, so every column keeps the same width and the rest stay empty.
    public const int RoomsPerPage = 5;

    // The Minimum seats choices ("2 or more" … "12 or more"). The sample rooms have 4, 6, 8 and 10 seats,
    // so every room size is one of the choices.
    private static readonly int[] MinSeatsChoices = [2, 4, 6, 8, 10, 12];

    // The query string names of the room filters, as opposed to the date, times and view state.
    public static readonly string[] FilterNames = ["campus", "building", "floor", "minSeats", "equipment"];

    // Makes the search usable: fills in the date and times the page will show, and drops values that cannot
    // match anything. After this call Date, Start and End are always set.
    public static void ApplyDefaults(RoomSearchInput input, DateTime campusNow)
    {
        var today = DateOnly.FromDateTime(campusNow);

        // Date and times: the same clean-up as the room page (a past date becomes today, times off the
        // 30-minute lists come from the default).
        (input.Date, input.Start, input.End) = BookingTimeOptions.Resolve(input.Date, input.Start, input.End, campusNow);

        CleanFilters(input);
        input.Page = Math.Max(input.Page, 1);

        // The calendar's month is only kept in the address while it differs from the chosen date's month.
        var shown = ShownMonth(input, today);
        input.Month = SameMonth(shown, input.Date.Value) ? null : MonthValue(shown);
    }

    // Filters: blank text means "not chosen". Minimum seats must be one of the dropdown's choices and equipment
    // one of the known names (kept in their fixed order), so the filter controls can always show what is applied.
    // Campus, building and floor are checked against the rooms by the controller, which has the repository.
    // Join a room cleans its room filters the same way.
    public static void CleanFilters(RoomFilterInput input)
    {
        input.Campus = string.IsNullOrWhiteSpace(input.Campus) ? null : input.Campus.Trim();
        input.Building = string.IsNullOrWhiteSpace(input.Building) ? null : input.Building.Trim();
        input.MinSeats = input.MinSeats is int seats && MinSeatsChoices.Contains(seats) ? seats : null;
        input.Equipment = EquipmentOptions.All.Where(input.Equipment.Contains).ToList();
    }

    // The month the desktop calendar shows: the one in the address ("yyyy-MM") when it can be read and is not
    // in the past, otherwise the chosen date's month. Returned as the first day of that month.
    public static DateOnly ShownMonth(RoomSearchInput input, DateOnly today) => ShownMonth(input.Month, input.Date, today);

    // The same rule for any search with a date and a calendar month (Join a room too).
    public static DateOnly ShownMonth(string? monthValue, DateOnly? date, DateOnly today)
    {
        var chosen = date ?? today;
        var hasMonth = DateOnly.TryParseExact(monthValue, "yyyy-MM", CultureInfo.InvariantCulture, DateTimeStyles.None, out var month);
        var current = new DateOnly(today.Year, today.Month, 1);
        // A month too far ahead to have a next month counts as unreadable, like the chosen date itself.
        return hasMonth && month >= current && month <= BookingTimeOptions.LatestDate ? month : new DateOnly(chosen.Year, chosen.Month, 1);
    }

    // How a calendar month is written in the query string.
    public static string MonthValue(DateOnly month) => month.ToString("yyyy-MM", CultureInfo.InvariantCulture);

    public static bool SameMonth(DateOnly a, DateOnly b) => a.Year == b.Year && a.Month == b.Month;

    // The filters in the form the room repository takes. Vacant only is left out on purpose: the page needs
    // the taken rooms too (for the match count), so free rooms are marked with IsFree instead.
    public static RoomSearch ToRoomSearch(RoomSearchInput input) => new()
    {
        Campus = input.Campus,
        Building = input.Building,
        Floor = input.Floor,
        MinCapacity = input.MinSeats,
        Equipment = [.. input.Equipment]
    };

    // Chosen filters, for "Filters (n)": one each for campus, building, floor and minimum seats, and one per equipment item.
    public static int ActiveFilterCount(RoomSearchInput input) =>
        (input.Campus != null ? 1 : 0)
        + (input.Building != null ? 1 : 0)
        + (input.Floor != null ? 1 : 0)
        + (input.MinSeats != null ? 1 : 0)
        + input.Equipment.Count;

    // Free at the chosen time: none of the room's loaded bookings overlaps it. Student bookings and campus blocks
    // (teaching, exams, maintenance) both count. This is the same overlap rule the repository uses when it saves a booking.
    public static bool IsFree(Room room, DateTime startUtc, DateTime endUtc) =>
        !room.Bookings.Any(booking =>
            booking.StartUtc < endUtc && (booking.EarlyEndedUtc ?? booking.EndUtc) > startUtc);

    // While a booking's room is being changed (bookingId), that booking is taken out of the loaded rooms'
    // bookings. Doing it once, right after the query, keeps the free check, the counts, the Selected block and
    // the timeline blocks in agreement: the booking's own time reads as free, which is also how the repository
    // judges it when the changes are saved. Without a booking id nothing changes.
    public static void LeaveOut(IEnumerable<Room> rooms, int? bookingId)
    {
        if (bookingId is not int id) return;
        foreach (var room in rooms)
        {
            room.Bookings = room.Bookings.Where(booking => booking.BookingId != id).ToList();
        }
    }

    /* The line under the selection on Book a room and the room page. Only an edited booking gets one: it keeps
       its old room and time until the changes are saved. A new booking shows no note (null). */
    public static string? ReserveNote(int? bookingId) => bookingId == null
        ? null
        : "Your current booking stays reserved until changes are saved.";

    // Room -> the model for a room result or room header, with its equipment in the fixed EquipmentOptions order.
    public static RoomTimelineModel ToRoomModel(Room room, bool isFreeAtSelection, string detailsHref) => new(
        room.RoomId,
        room.Name,
        room.Building,
        room.Floor,
        room.Capacity,
        EquipmentOptions.All.Where(room.Equipment.Contains).ToList(),
        isFreeAtSelection,
        detailsHref);

    // A room's blocks for one campus day, in time order, for the timeline. The room must be loaded with that day's bookings.
    // Every student booking shows as "Booked", the demo student's own included: no title or name is shown.
    // A campus block (teaching, exam, maintenance) shows its title. selection is the chosen time on the selected
    // room, or null; it never overlaps another block, because a room is only selected while it is free then.
    public static List<TimelineBlockModel> ToBlocks(Room room, DateOnly date, (TimeOnly Start, TimeOnly End)? selection)
    {
        var blocks = new List<TimelineBlockModel>();
        foreach (var booking in room.Bookings)
        {
            var isStudentBooking = booking.Type == BookingType.StudentBooking;
            var block = ToBlock(
                isStudentBooking ? TimelineBlockKind.Booked : TimelineBlockKind.Unavailable,
                isStudentBooking ? "Booked" : booking.Title,
                CampusTimeConversion.TryToConvertToCampusTime(booking.StartUtc),
                CampusTimeConversion.TryToConvertToCampusTime(booking.EarlyEndedUtc ?? booking.EndUtc),
                date);
            if (block != null) blocks.Add(block);
        }

        if (selection is (var start, var end))
        {
            var block = ToBlock(TimelineBlockKind.Selected, "Selected", date.ToDateTime(start), date.ToDateTime(end), date);
            if (block != null) blocks.Add(block);
        }

        return blocks.OrderBy(block => block.OffsetHours).ToList();
    }

    // One block, placed on the 08:00–22:00 grid of the given day. The app only makes bookings inside those hours,
    // but a row from elsewhere could start earlier, end later or run past midnight: the part on the grid is drawn,
    // the text keeps the real times, and a block with no part on the grid is left out (null).
    private static TimelineBlockModel? ToBlock(TimelineBlockKind kind, string label, DateTime campusStart, DateTime campusEnd, DateOnly date)
    {
        var opening = date.ToDateTime(BookingTimeOptions.Opening);
        var closing = date.ToDateTime(BookingTimeOptions.Closing);
        var drawnStart = campusStart > opening ? campusStart : opening;
        var drawnEnd = campusEnd < closing ? campusEnd : closing;
        if (drawnEnd <= drawnStart)
        {
            return null;
        }

        return new TimelineBlockModel(
            kind,
            label,
            BookingDisplay.TimeRangeText(campusStart, campusEnd),
            OffsetHours: (decimal)(drawnStart - opening).TotalMinutes / 60,
            LengthHours: (decimal)(drawnEnd - drawnStart).TotalMinutes / 60);
    }

    // One desktop page of room columns. A page number past the end (after a filter removed rooms) becomes the last page.
    public static (List<T> Items, int Page, int PageCount) PageOf<T>(IReadOnlyList<T> items, int page)
    {
        var pageCount = Math.Max(1, (items.Count + RoomsPerPage - 1) / RoomsPerPage);
        page = Math.Clamp(page, 1, pageCount);
        return (items.Skip((page - 1) * RoomsPerPage).Take(RoomsPerPage).ToList(), page, pageCount);
    }

    // The search as query string fields, in a fixed order. Used for links that keep the current search and for
    // the hidden fields that carry the parts of it a form has no control for. Values that are not set are left out.
    public static List<KeyValuePair<string, string?>> Fields(RoomSearchInput input)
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
        Add("vacantOnly", input.VacantOnly ? "true" : null);
        Add("roomId", input.RoomId?.ToString());
        Add("bookingId", input.BookingId?.ToString());
        Add("draft", input.Draft);
        Add("draftReturn", input.DraftReturn);
        Add("month", input.Month);
        Add("page", input.Page > 1 ? input.Page.ToString() : null);
        return fields;
    }

    // The fields with the given names only, or all but those names.
    public static List<KeyValuePair<string, string?>> Only(IEnumerable<KeyValuePair<string, string?>> fields, params string[] names) =>
        fields.Where(field => names.Contains(field.Key)).ToList();

    public static List<KeyValuePair<string, string?>> Without(IEnumerable<KeyValuePair<string, string?>> fields, params string[] names) =>
        fields.Where(field => !names.Contains(field.Key)).ToList();

    // Options for the Date dropdown: today and the following days, plus the chosen date when it lies outside them,
    // so the dropdown always shows the date in use. A later date can come from the desktop calendar or a typed
    // address. A past date only reaches the room page's error state (a page left open overnight), where the
    // field keeps it next to its message.
    public static List<SelectListItem> DateOptions(DateOnly selected, DateTime campusNow)
    {
        var today = DateOnly.FromDateTime(campusNow);
        var dates = Enumerable.Range(0, DateOptionDays).Select(today.AddDays).ToList();
        if (selected > dates[^1])
        {
            dates.Add(selected);
        }
        else if (selected < today)
        {
            dates.Insert(0, selected);
        }

        return dates
            .Select(date => new SelectListItem(BookingDisplay.DateText(date.ToDateTime(TimeOnly.MinValue)), BookingTimeOptions.Value(date)))
            .ToList();
    }

    // Options for a Start or End dropdown ("14:00").
    public static List<SelectListItem> TimeOptions(IReadOnlyList<TimeOnly> times) =>
        times.Select(time => new SelectListItem(BookingTimeOptions.Value(time), BookingTimeOptions.Value(time))).ToList();

    // Options for a Start or End dropdown that must also show what was sent, after Continue to booking failed.
    // A time on the list needs nothing extra. A time outside 08:00–22:00 is kept as an option, so the field
    // shows the value its message is about. Anything else counts as missing and gets the blank option.
    public static List<SelectListItem> TimeOptions(IReadOnlyList<TimeOnly> times, TimeOnly? submitted)
    {
        var options = TimeOptions(times);
        if (submitted is not TimeOnly time || (!times.Contains(time) && BookingTimeOptions.IsInsideHours(time)))
        {
            return WithBlank(options);
        }

        if (!times.Contains(time))
        {
            var kept = new SelectListItem(BookingTimeOptions.Value(time), BookingTimeOptions.Value(time));
            options.Insert(time < BookingTimeOptions.Opening ? 0 : options.Count, kept);
        }
        return options;
    }

    // A blank first option for a dropdown whose value is missing, as on the booking form's empty state.
    public static List<SelectListItem> WithBlank(IEnumerable<SelectListItem> options) => WithPlaceholder("", options);

    // The model for the filter controls. The three lists come from the repository and are already narrowed to the
    // chosen campus and building, so a child list is empty until its parent is chosen.
    public static RoomFiltersModel ToFiltersModel(
        RoomSearchInput input, IEnumerable<string> campuses, IEnumerable<string> buildings, IEnumerable<int> floors,
        string clearFiltersHref, string resultsHref) =>
        ToFiltersModel(input, campuses, buildings, floors, clearFiltersHref, resultsHref, Without(Without(Fields(input), FilterNames), "page"));

    // The same for any search with room filters. carriedFields are the parts of the search the filters page keeps as hidden fields.
    public static RoomFiltersModel ToFiltersModel(
        RoomFilterInput input, IEnumerable<string> campuses, IEnumerable<string> buildings, IEnumerable<int> floors,
        string clearFiltersHref, string resultsHref, IReadOnlyList<KeyValuePair<string, string?>> carriedFields) => new()
        {
            Input = input,
            CampusOptions = WithPlaceholder("Choose a campus", campuses.Select(campus => new SelectListItem(campus, campus))),
            BuildingOptions = WithPlaceholder("Choose a building", buildings.Select(building => new SelectListItem(building, building))),
            FloorOptions = WithPlaceholder("Choose a floor", floors.Select(floor => new SelectListItem($"Floor {floor}", floor.ToString()))),
            MinSeatsOptions = WithPlaceholder("Choose minimum seats", MinSeatsChoices.Select(seats => new SelectListItem($"{seats} or more", seats.ToString()))),
            CarriedFields = carriedFields,
            ClearFiltersHref = clearFiltersHref,
            ResultsHref = resultsHref
        };

    // The month calendar for the desktop sidebar, Monday first. dayHref and monthHref build the addresses, so this
    // method needs no knowledge of routing. A day that has passed gets no address; neither does a month before this one.
    public static MonthCalendarModel ToCalendar(
        DateOnly shownMonth, DateOnly selected, DateOnly today, Func<DateOnly, string> dayHref, Func<DateOnly, string> monthHref)
    {
        var first = new DateOnly(shownMonth.Year, shownMonth.Month, 1);
        var days = Enumerable.Range(0, DateTime.DaysInMonth(first.Year, first.Month)).Select(first.AddDays);

        // Blank cells before the 1st so it lands under its weekday (DayOfWeek counts from Sunday; the calendar from Monday).
        var leadingBlanks = ((int)first.DayOfWeek + 6) % 7;
        var cells = Enumerable.Repeat<CalendarDayModel?>(null, leadingBlanks)
            .Concat(days.Select(day => new CalendarDayModel(
                day.Day,
                day.ToString("dddd d MMMM yyyy", CultureInfo.InvariantCulture),
                day >= today ? dayHref(day) : null,
                day == selected)))
            .ToList();
        while (cells.Count % 7 != 0)
        {
            cells.Add(null);
        }

        return new MonthCalendarModel(
            first.ToString("MMMM yyyy", CultureInfo.InvariantCulture),
            first > new DateOnly(today.Year, today.Month, 1) ? monthHref(first.AddMonths(-1)) : null,
            monthHref(first.AddMonths(1)),
            cells.Chunk(7).ToList());
    }

    // A filter dropdown starts with its "Choose …" option, which has no value and means "not chosen".
    private static List<SelectListItem> WithPlaceholder(string placeholder, IEnumerable<SelectListItem> options) =>
        [new SelectListItem(placeholder, ""), .. options];
}
