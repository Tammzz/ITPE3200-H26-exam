using Microsoft.AspNetCore.Mvc;
using RoomBooking.DAL;
using RoomBooking.Helpers;
using RoomBooking.Models;
using RoomBooking.ViewModels;

namespace RoomBooking.Controllers;

public class RoomsController : Controller
{
    private readonly IRoomRepository _roomRepository;
    private readonly ILogger<RoomsController> _logger; // For the QA & Reliability owner's log calls (spec 03, Error hand-off).

    public RoomsController(IRoomRepository roomRepository, ILogger<RoomsController> logger)
    {
        _roomRepository = roomRepository;
        _logger = logger;
    }

    // Book a room (screens 01 to 01g). The search arrives in the query string, so every state has its own address.
    // One model serves both layouts: the mobile and tablet list of free rooms, and the desktop sidebar,
    // toolbar, room columns with their timeline, and the selection bar once a room is selected.
    public async Task<IActionResult> Index(RoomSearchInput q)
    {
        // "Now" in campus time decides today's date and the default start time.
        var campusNow = CampusTimeConversion.TryToConvertToCampusTime(DateTime.UtcNow);
        var today = DateOnly.FromDateTime(campusNow);
        RoomSearchBuilder.ApplyDefaults(q, campusNow);
        var (campuses, buildings, floors) = await CheckLocationFilters(q);
        var date = q.Date!.Value;
        var start = q.Start!.Value;
        var end = q.End!.Value;

        // The form helpers show what ModelState holds before they look at the model, so ModelState is reset to the
        // date and times the page actually uses. Without this a typed address such as ?start=07:00 would leave
        // the dropdown on the wrong option, and a value the binder could not read would show its own error text.
        ModelState.Clear();
        ShowInForm(nameof(q.Date), BookingTimeOptions.Value(date));
        ShowInForm(nameof(q.Start), BookingTimeOptions.Value(start));
        ShowInForm(nameof(q.End), BookingTimeOptions.Value(end));

        // The one check on this page: the end must be after the start. The message shows under End and no room
        // is listed. The other date and time rules are checked on Continue to booking.
        var endError = BookingTimeValidator.EndAfterStartError(start, end);
        if (endError != null)
        {
            ModelState.AddModelError(nameof(q.End), endError);
        }
        var hasValidTime = endError == null;

        // One query serves every layout: the rooms that pass the filters, each with that campus day's bookings.
        var (dayStartUtc, dayEndUtc) = CampusTimeConversion.CampusDayTimelineRange(date);
        var matches = (await _roomRepository.GetRoomsWithBookings(dayStartUtc, dayEndUtc, RoomSearchBuilder.ToRoomSearch(q))).ToList();
        var totalRooms = (await _roomRepository.GetAllRooms()).Count();

        // The chosen campus times in UTC, to compare with the stored bookings. The conversion only fails inside a
        // clock change (02:00–03:00), which the 08:00–22:00 options never reach; if it did, no room is marked free.
        var startUtc = default(DateTime);
        var endUtc = default(DateTime);
        var canCheck = hasValidTime
            && CampusTimeConversion.TryConvertToUtc(date.ToDateTime(start), out startUtc)
            && CampusTimeConversion.TryConvertToUtc(date.ToDateTime(end), out endUtc);
        var freeRoomIds = matches
            .Where(room => canCheck && RoomSearchBuilder.IsFree(room, startUtc, endUtc))
            .Select(room => room.RoomId)
            .ToHashSet();

        // A selected room only stays selected while it is among the results and free at the chosen time.
        // Otherwise it is dropped here, so no link or hidden field carries it further.
        if (q.RoomId is int selectedRoomId && !freeRoomIds.Contains(selectedRoomId))
        {
            q.RoomId = null;
        }

        // Desktop columns: every matching room, or only the free ones with Vacant only, five per page.
        // Nothing is listed while the time is not valid, the same as on mobile.
        var columns = !hasValidTime ? new List<Room>()
            : q.VacantOnly ? matches.Where(room => freeRoomIds.Contains(room.RoomId)).ToList()
            : matches;
        var (pageRooms, page, pageCount) = RoomSearchBuilder.PageOf(columns, q.Page);
        q.Page = page;

        // From here on the search is final, so links can be built from it.
        // Only the rooms on this page of columns get their blocks, because only their timeline is shown.
        // The selected room also gets the chosen time as its Selected block.
        var pageRoomIds = pageRooms.Select(room => room.RoomId).ToHashSet();
        var dateText = BookingDisplay.DateText(date.ToDateTime(TimeOnly.MinValue));
        var rooms = matches.Select(room =>
        {
            var isFree = freeRoomIds.Contains(room.RoomId);
            var state = room.RoomId == q.RoomId ? RoomAvailability.Selected
                : isFree ? RoomAvailability.Available
                : RoomAvailability.Unavailable;
            return RoomSearchBuilder.ToRoomModel(room, isFree, RoomPageHref(room.RoomId, q)) with
            {
                State = state,
                SelectHref = state == RoomAvailability.Available ? LinkWith(q, search => search.RoomId = room.RoomId) : null,
                Blocks = pageRoomIds.Contains(room.RoomId)
                    ? RoomSearchBuilder.ToBlocks(room, date, state == RoomAvailability.Selected ? (start, end) : null)
                    : [],
                BlocksLabel = $"{room.Name}, {dateText}"
            };
        }).ToList();

        // The selection bar: the selected room with the chosen date and time. The room stays selected on every
        // page of columns, so the bar shows even when its column is on another page.
        var selectedRoom = rooms.FirstOrDefault(room => room.State == RoomAvailability.Selected);
        var selection = selectedRoom == null ? null : new SelectionModel(
            $"{selectedRoom.Name} · {dateText} · {BookingDisplay.TimeRangeText(date.ToDateTime(start), date.ToDateTime(end))}",
            ContinueHref(q));

        // Another day keeps the times, filters and selected room; it starts on the first page of rooms and
        // puts the calendar back on that day's month.
        string DayHref(DateOnly day) => LinkWith(q, search =>
        {
            search.Date = day;
            search.Page = 1;
            search.Month = null;
        });

        // Another month only turns the calendar; the search itself stays as it is.
        string MonthHref(DateOnly month) => LinkWith(q, search =>
            search.Month = RoomSearchBuilder.SameMonth(month, date) ? null : RoomSearchBuilder.MonthValue(month));

        var clearFiltersHref = BookRoomHref(RoomSearchBuilder.Without(RoomSearchBuilder.Without(RoomSearchBuilder.Fields(q), RoomSearchBuilder.FilterNames), "page"));

        return View(new RoomSearchViewModel
        {
            Input = q,
            DateOptions = RoomSearchBuilder.DateOptions(date, campusNow),
            StartOptions = RoomSearchBuilder.TimeOptions(BookingTimeOptions.StartTimes),
            EndOptions = RoomSearchBuilder.TimeOptions(BookingTimeOptions.EndTimes),
            Filters = RoomSearchBuilder.ToFiltersModel(q, campuses, buildings, floors, clearFiltersHref, resultsHref: BookRoomHref(RoomSearchBuilder.Fields(q))),
            Calendar = RoomSearchBuilder.ToCalendar(RoomSearchBuilder.ShownMonth(q, today), date, today, DayHref, MonthHref),
            Stepper = new DateStepperModel(
                dateText,
                PreviousHref: date > today ? DayHref(date.AddDays(-1)) : null,
                NextHref: DayHref(date.AddDays(1)),
                TodayHref: DayHref(today)),
            HasValidTime = hasValidTime,
            CarriedFields = RoomSearchBuilder.Only(RoomSearchBuilder.Fields(q), "roomId", "bookingId", "month"),
            Rooms = rooms,
            DesktopRooms = rooms.Where(room => pageRoomIds.Contains(room.RoomId)).ToList(),
            Pager = columns.Count == 0 ? null : new RoomPagerModel(
                PreviousHref: page > 1 ? LinkWith(q, search => search.Page = page - 1) : null,
                NextHref: page < pageCount ? LinkWith(q, search => search.Page = page + 1) : null),
            Selection = selection,
            TotalRooms = totalRooms,
            MatchCount = rooms.Count,
            FreeCount = freeRoomIds.Count,
            ActiveFilterCount = RoomSearchBuilder.ActiveFilterCount(q),
            ClearFiltersHref = clearFiltersHref
        });
    }

    // Filter rooms (mobile and tablet page, screens 01b). It opens with the search from Book a room and its form
    // goes back there (GET /Rooms), so the chosen filters end up in the address like the date and times.
    public async Task<IActionResult> Filters(RoomSearchInput q)
    {
        var campusNow = CampusTimeConversion.TryToConvertToCampusTime(DateTime.UtcNow);
        RoomSearchBuilder.ApplyDefaults(q, campusNow);
        var (campuses, buildings, floors) = await CheckLocationFilters(q);

        // The dropdowns read ModelState before the model. Clearing it makes them show the checked values,
        // so a building that was dropped does not come back as the selected option.
        ModelState.Clear();

        var fields = RoomSearchBuilder.Fields(q);
        return View(RoomSearchBuilder.ToFiltersModel(
            q, campuses, buildings, floors,
            clearFiltersHref: BookRoomHref(RoomSearchBuilder.Without(RoomSearchBuilder.Without(fields, RoomSearchBuilder.FilterNames), "page")),
            resultsHref: BookRoomHref(fields)));
    }

    // The buildings on a campus, for the Building dropdown (site.js asks for them when Campus changes).
    // A JSON array of names; no ids or other room data leave the server.
    public async Task<IActionResult> Buildings(string? campus)
    {
        if (string.IsNullOrWhiteSpace(campus))
        {
            return Json(Array.Empty<string>());
        }
        return Json(await _roomRepository.GetBuildings(campus));
    }

    // The floors of a building, for the Floor dropdown (site.js asks for them when Building changes).
    // A JSON array of floor numbers.
    public async Task<IActionResult> Floors(string? campus, string? building)
    {
        if (string.IsNullOrWhiteSpace(campus) || string.IsNullOrWhiteSpace(building))
        {
            return Json(Array.Empty<int>());
        }
        return Json(await _roomRepository.GetFloors(campus, building));
    }

    // Checks campus, building and floor against the rooms, in that order, and returns the options for the three
    // dropdowns. A building belongs to its campus and a floor to its building, so a value that does not fit is
    // dropped, together with everything below it. That happens with a typed address, and without JavaScript
    // when the campus is changed while a building is still chosen.
    private async Task<(List<string> Campuses, List<string> Buildings, List<int> Floors)> CheckLocationFilters(RoomSearchInput q)
    {
        var campuses = (await _roomRepository.GetCampuses()).ToList();
        if (q.Campus == null || !campuses.Contains(q.Campus))
        {
            q.Campus = null;
        }

        var buildings = q.Campus == null ? new List<string>() : (await _roomRepository.GetBuildings(q.Campus)).ToList();
        if (q.Building == null || !buildings.Contains(q.Building))
        {
            q.Building = null;
        }

        var floors = q.Building == null ? new List<int>() : (await _roomRepository.GetFloors(q.Campus!, q.Building)).ToList();
        if (q.Floor is not int floor || !floors.Contains(floor))
        {
            q.Floor = null;
        }

        return (campuses, buildings, floors);
    }

    // Puts a value in ModelState as text, which is what the Field template's dropdown compares with its options.
    private void ShowInForm(string field, string value) => ModelState.SetModelValue(field, value, value);

    // Book a room with the given query string fields.
    private string BookRoomHref(IEnumerable<KeyValuePair<string, string?>> fields) =>
        Url.Action(nameof(Index)) + QueryString.Create(fields);

    // Book a room with the current search and one change to it (another day, page, month or selected room).
    private string LinkWith(RoomSearchInput q, Action<RoomSearchInput> change)
    {
        var search = q.Copy();
        change(search);
        return BookRoomHref(RoomSearchBuilder.Fields(search));
    }

    // Continue to booking on the desktop selection bar. Desktop has no room page, so it goes straight to
    // Add booking details with the selected room, date and times; the form checks them (spec 03, validation).
    // While a room is being changed for an existing booking, it goes back to that booking's edit form with the room.
    // Both arrive in later build steps (6 and 8), so the addresses are written out here for now.
    private string ContinueHref(RoomSearchInput q)
    {
        var fields = RoomSearchBuilder.Fields(q);
        return q.BookingId is int bookingId
            ? Url.Content($"~/Bookings/Edit/{bookingId}") + QueryString.Create(RoomSearchBuilder.Only(fields, "roomId"))
            : Url.Content("~/Bookings/Create") + QueryString.Create(RoomSearchBuilder.Only(fields, "roomId", "date", "start", "end"));
    }

    // The room page for one room, with the chosen date and times (and the booking being changed, when there is one).
    // Rooms/Details arrives in build step 5, so the address is written out here for now.
    private string RoomPageHref(int roomId, RoomSearchInput q) =>
        Url.Content($"~/Rooms/Details/{roomId}")
        + QueryString.Create(RoomSearchBuilder.Only(RoomSearchBuilder.Fields(q), "date", "start", "end", "bookingId"));
}
