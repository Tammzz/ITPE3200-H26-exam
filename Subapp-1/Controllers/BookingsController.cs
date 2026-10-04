using System.Globalization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using RoomBooking.DAL;
using RoomBooking.Helpers;
using RoomBooking.Models;
using RoomBooking.ViewModels;

namespace RoomBooking.Controllers;

// My bookings and the create journey. The controller owns address clean-up, input validation and mapping;
// repositories own existence and overlap checks.
[ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
public class BookingsController : Controller
{
    private readonly IRoomRepository _rooms;
    private readonly IBookingRepository _bookings;
    private readonly BookingDraftProtection _drafts;
    private readonly ILogger<BookingsController> _logger; // Reserved for the QA owner's logging integration.

    public BookingsController(IRoomRepository rooms, IBookingRepository bookings,
        BookingDraftProtection drafts, ILogger<BookingsController> logger)
    {
        _rooms = rooms;
        _bookings = bookings;
        _drafts = drafts;
        _logger = logger;
    }

    // My bookings (screens 05 to 05g, 09, 10 and 12). The whole list state lives in the address:
    // tab, search, range (always the applied range) and filters=open for the panel.
    [HttpGet]
    public async Task<IActionResult> Index(string? tab, string? search, string? range, string? filters)
    {
        var state = BookingListBuilder.Read(tab, search, range, filters);

        // One clock reading splits Upcoming from Past and picks the week.
        var nowUtc = DateTime.UtcNow;
        var today = DateOnly.FromDateTime(CampusTimeConversion.TryToConvertToCampusTime(nowUtc));
        var week = state.ThisWeek ? BookingListBuilder.Week(today) : null;

        // The repository ignores a range unless both bounds are set, so they are sent together or not at all.
        var bookings = (await _bookings.GetBookings(new BookingListQuery
        {
            Organiser = DemoStudent.Name,
            Tab = state.Tab,
            Search = state.Search,
            FromUtc = week?.FromUtc,
            ToUtc = week?.ToUtc,
            NowUtc = nowUtc
        })).ToList();

        // Every link closes the panel except the filter button, which toggles it.
        var closed = state with { FiltersOpen = false };
        var clearSearchHref = ListHref(closed with { Search = null });
        var clearFiltersHref = ListHref(closed with { ThisWeek = false });

        // The dropdown reads ModelState before the model, so an unknown range in the address would leave it unselected.
        ModelState.Clear();
        return View(new BookingListViewModel
        {
            Tab = state.Tab,
            Search = state.Search,
            Range = state.Range,
            FiltersOpen = state.FiltersOpen,
            // Booking details arrive in the next build step, so the address is written out here for now.
            Items = bookings.Select(b => BookingDisplay.ToCard(b, Url.Content($"~/Bookings/Details/{b.BookingId}"))).ToList(),
            CountText = BookingListBuilder.CountText(bookings.Count, state.Search, week),
            Tabs = new BookingTabsModel(state.Tab,
                ListHref(closed with { Tab = BookingTab.Upcoming }),
                ListHref(closed with { Tab = BookingTab.Past })),
            RangeOptions =
            [
                new SelectListItem("Any time", BookingListBuilder.AnyRange, !state.ThisWeek),
                new SelectListItem("This week", BookingListBuilder.WeekRange, state.ThisWeek)
            ],
            FiltersHref = ListHref(state with { FiltersOpen = !state.FiltersOpen }),
            ClearSearchHref = clearSearchHref,
            ClearFiltersHref = clearFiltersHref,
            Empty = bookings.Count > 0 ? null
                : BookingListBuilder.EmptyPanel(state, Url.Action("Index", "Rooms")!, clearSearchHref, clearFiltersHref)
        });
    }

    // Initial selection, unchanged draft return, or an explicit selection accepted from the room journey.
    [HttpGet]
    public async Task<IActionResult> Create(int roomId, DateOnly? date, TimeOnly? start, TimeOnly? end,
        string? draft, string? draftReturn)
    {
        var input = new BookingFormInput { RoomId = roomId, Date = date, Start = start, End = end };
        ModelState.Clear();
        if (draft != null || draftReturn != null)
        {
            var snapshot = _drafts.Read(draft);
            if (snapshot == null || draftReturn is not ("restore" or "selection")) return DraftUnavailable();
            input = snapshot.ToInput();
            if (draftReturn == "selection")
            {
                if (snapshot.Purpose == "return") return DraftUnavailable();
                if (snapshot.Purpose == "change-room") input.RoomId = roomId;
                input.Date = date;
                input.Start = start;
                input.End = end;
            }
            // Text remains exact on return, including whitespace which MVC normally turns into null.
            ShowValue("Title", snapshot.Title);
            ShowValue("Description", snapshot.Description);
        }
        var room = await _rooms.GetById(input.RoomId);
        return room == null ? NotFound() : Form(input, room);
    }

    // Navigation posts current controls even without JavaScript. It neither validates a booking nor saves one.
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Navigate(BookingNavigationInput navigation)
    {
        if (navigation.Command is not ("change-room" or "edit-time")) return BadRequest();
        var room = await _rooms.GetById(navigation.Input.RoomId);
        if (room == null) return NotFound();
        var payload = _drafts.Protect(Capture(navigation.Input, navigation.Command));
        var values = new { id = room.RoomId, date = Attempted("Date"), start = Attempted("Start"),
            end = Attempted("End"), draft = payload, draftReturn = "selection" };
        return navigation.Command == "edit-time"
            ? RedirectToAction("Details", "Rooms", values)
            : RedirectToAction("Index", "Rooms", new { values.date, values.start, values.end, values.draft, values.draftReturn });
    }

    // Review deliberately does not call Create or reserve availability. It renders directly after validation.
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Review([Bind(Prefix = "Input")] BookingFormInput input)
    {
        var room = await _rooms.GetById(input.RoomId);
        if (room == null) return NotFound();
        var banner = Validate(input, out _, out _);
        if (!ModelState.IsValid) return Form(input, room, banner);
        var payload = _drafts.Protect(Capture(input, "return"));
        var back = Url.Action(nameof(Create), new { draft = payload, draftReturn = "restore" })!;
        ViewData["ActiveNav"] = "Rooms";
        return View(new BookingReviewViewModel(input, Receipt(input, room), back));
    }

    // Hidden fields are untrusted input. A fresh clock reading rejects a start that passed during Review.
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind(Prefix = "Input")] BookingFormInput input)
    {
        var room = await _rooms.GetById(input.RoomId);
        if (room == null) return NotFound();
        var banner = Validate(input, out var startUtc, out var endUtc);
        if (!ModelState.IsValid) return Form(input, room, banner);

        var booking = new Booking
        {
            // The title is saved without spaces around it; the Required rule has already rejected an empty one.
            RoomId = input.RoomId, Title = input.Title.Trim(), Description = input.Description,
            StartUtc = startUtc, EndUtc = endUtc, Name = DemoStudent.Name, Type = BookingType.StudentBooking
        };
        var result = await _bookings.Create(booking);
        switch (result)
        {
            case ResultsFromBooking.Success:
                return RedirectToAction(nameof(Confirmation), new { id = booking.BookingId });
            case ResultsFromBooking.Clash:
                return Form(input, room, BookingTimeValidator.RoomUnavailable, clash: true);
            case ResultsFromBooking.NotFoundRoom:
                return NotFound();
            case ResultsFromBooking.InvalidTimeRange:
                ModelState.AddModelError("Input.End", $"Choose an end time after {BookingTimeOptions.Value(input.Start!.Value)}.");
                return Form(input, room, "The end time must be later than the start time.");
            default:
                throw new InvalidOperationException("Unexpected booking creation result.");
        }
    }

    // Confirmation reads the persisted record; it never fabricates a successful booking from posted values.
    [HttpGet]
    public async Task<IActionResult> Confirmation(int id)
    {
        var booking = await _bookings.FindBookingById(id);
        if (booking == null) return NotFound();
        var start = CampusTimeConversion.TryToConvertToCampusTime(booking.StartUtc);
        var end = CampusTimeConversion.TryToConvertToCampusTime(booking.EndUtc);
        var input = new BookingFormInput { RoomId = booking.RoomId, Title = booking.Title, Description = booking.Description,
            Date = DateOnly.FromDateTime(start), Start = TimeOnly.FromDateTime(start), End = TimeOnly.FromDateTime(end) };
        ViewData["ActiveNav"] = "Rooms";
        return View(Receipt(input, booking.Room) with { BookingId = booking.BookingId, BookedBy = booking.Name });
    }

    // A missing/expired/altered draft is visible, rather than silently dropping an unfinished booking.
    [HttpGet]
    public IActionResult DraftUnavailable()
    {
        ViewData["ActiveNav"] = "Rooms";
        return View("DraftUnavailable");
    }

    // Annotations retain title/description errors; only time binder errors are replaced with approved copy.
    private string? Validate(BookingFormInput input, out DateTime startUtc, out DateTime endUtc)
    {
        startUtc = endUtc = default;
        var now = CampusTimeConversion.TryToConvertToCampusTime(DateTime.UtcNow);
        input.Date = BookingTimeOptions.Readable(input.Date);
        foreach (var field in new[] { "Date", "Start", "End" }) ModelState.Remove("Input." + field);
        var errors = BookingTimeValidator.Validate(input.Date, input.Start, input.End, now);
        foreach (var error in errors) ModelState.AddModelError("Input." + error.Field, error.Message);

        // Campus-local Date + Time has no machine-local offset. Oslo supplies both summer and winter offsets.
        if (errors.Count == 0)
        {
            if (!CampusTimeConversion.TryConvertToUtc(input.Date!.Value.ToDateTime(input.Start!.Value), out startUtc))
                ModelState.AddModelError("Input.Start", "This time doesn't exist on that date. Choose another time.");
            if (!CampusTimeConversion.TryConvertToUtc(input.Date!.Value.ToDateTime(input.End!.Value), out endUtc))
                ModelState.AddModelError("Input.End", "This time doesn't exist on that date. Choose another time.");
        }
        var missingTitle = string.IsNullOrWhiteSpace(input.Title);
        var textErrors = new[] { "Input.Title", "Input.Description" }.Any(key => ModelState[key]?.Errors.Count > 0);
        if (missingTitle && errors.Count == 0 && ModelState["Input.Description"]?.Errors.Count is not > 0)
            return "Enter a booking title.";
        if (missingTitle && errors.Count > 0 && errors.All(e => e.Rule == BookingTimeRule.Missing)
            && ModelState["Input.Description"]?.Errors.Count is not > 0)
            return "Enter a title and select a date, start time and end time.";
        if (textErrors) return "Check the highlighted fields.";
        return BookingTimeValidator.Banner(errors) ?? (ModelState.IsValid ? null : "Check the highlighted fields.");
    }

    // Reuse the existing dropdown helpers. Invalid selections never get silently replaced by a bookable default.
    private ViewResult Form(BookingFormInput input, Room room, string? banner = null, bool clash = false)
    {
        input.Date = BookingTimeOptions.Readable(input.Date);
        var now = CampusTimeConversion.TryToConvertToCampusTime(DateTime.UtcNow);
        var validStart = input.Start is TimeOnly s && BookingTimeOptions.StartTimes.Contains(s);
        var validEnd = input.End is TimeOnly e && BookingTimeOptions.EndTimes.Contains(e);
        ShowValue("Date", input.Date is DateOnly day ? BookingTimeOptions.Value(day) : "");
        ShowValue("Start", input.Start is TimeOnly start && (validStart || !BookingTimeOptions.IsInsideHours(start)) ? BookingTimeOptions.Value(start) : "");
        ShowValue("End", input.End is TimeOnly end && (validEnd || !BookingTimeOptions.IsInsideHours(end)) ? BookingTimeOptions.Value(end) : "");
        ViewData["ActiveNav"] = "Rooms";
        return View("Create", new BookingFormViewModel
        {
            Input = input,
            Room = new RoomSummaryModel(room.Name, room.Capacity, EquipmentOptions.All.Where(room.Equipment.Contains).ToList(), room.Campus, room.Building, room.Floor),
            Banner = banner == null ? null : new BannerModel(BannerType.Error, banner), Clash = clash,
            EditTime = input.Date == null || !validStart || !validEnd || new[] { "Date", "Start", "End" }.Any(f => ModelState["Input." + f]?.Errors.Count > 0),
            DateText = input.Date is DateOnly d ? BookingDisplay.DateText(d.ToDateTime(TimeOnly.MinValue)) : "",
            TimeText = input.Start is TimeOnly a && input.End is TimeOnly b ? BookingTimeOptions.Value(a) + "–" + BookingTimeOptions.Value(b) : "",
            DateOptions = input.Date is DateOnly chosen ? RoomSearchBuilder.DateOptions(chosen, now)
                : RoomSearchBuilder.WithBlank(RoomSearchBuilder.DateOptions(DateOnly.FromDateTime(now), now)),
            StartOptions = RoomSearchBuilder.TimeOptions(BookingTimeOptions.StartTimes, input.Start),
            EndOptions = RoomSearchBuilder.TimeOptions(BookingTimeOptions.EndTimes, input.End)
        });
    }

    // Capture attempted text before model-binding normalisation; protected snapshots are only navigation data.
    private string Attempted(string field) => ModelState["Input." + field]?.AttemptedValue ?? "";
    private BookingDraft Capture(BookingFormInput input, string purpose) => new(purpose,
        Attempted("Title"), Attempted("Description"), input.RoomId.ToString(CultureInfo.InvariantCulture),
        ModelState["Input.Date"]?.AttemptedValue ?? (input.Date is DateOnly d ? BookingTimeOptions.Value(d) : ""),
        ModelState["Input.Start"]?.AttemptedValue ?? (input.Start is TimeOnly s ? BookingTimeOptions.Value(s) : ""),
        ModelState["Input.End"]?.AttemptedValue ?? (input.End is TimeOnly e ? BookingTimeOptions.Value(e) : ""));
    private void ShowValue(string field, string value) => ModelState.SetModelValue("Input." + field, value, value);

    // A My bookings address for a list state; defaults are left out of the address.
    private string ListHref(BookingListState state) => Url.Action(nameof(Index), "Bookings",
        new RouteValueDictionary(BookingListBuilder.Fields(state).Select(f => new KeyValuePair<string, object?>(f.Key, f.Value))))!;

    // Formatted receipt content is shared by Review and Confirmation. Only known room maps are exposed.
    private static BookingReceiptModel Receipt(BookingFormInput input, Room room)
    {
        var start = input.Date!.Value.ToDateTime(input.Start!.Value);
        var end = input.Date.Value.ToDateTime(input.End!.Value);
        var minutes = (int)(end - start).TotalMinutes;
        var hours = minutes / 60;
        var duration = hours == 0 ? "30 minutes" : $"{hours} {(hours == 1 ? "hour" : "hours")}" + (minutes % 60 == 0 ? "" : " 30 minutes");
        var time = BookingDisplay.TimeRangeText(start, end) + $" ({duration})";
        return new(input.Title, input.Description, room.Name, $"{room.Campus} · {room.Building} · Floor {room.Floor}",
            BookingDisplay.DateText(start), time, start.ToString("ddd, d MMM", CultureInfo.InvariantCulture) + " · " + time,
            DemoStudent.Name, FloorPlans.For(room));
    }
}
