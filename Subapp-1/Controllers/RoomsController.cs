using Microsoft.AspNetCore.Mvc;
using RoomBooking.DAL;
using RoomBooking.Helpers;
using RoomBooking.Models;
using RoomBooking.Service;
using RoomBooking.ViewModels;

namespace RoomBooking.Controllers;

public class RoomsController : Controller
{
    private readonly IRoomRepository _roomRepository;
    // Only to check the booking whose room is being changed (bookingId). Book a room itself stays open to guests.
    private readonly ICurrentStudentService _currentStudent;
    private readonly IBookingAccessService _access;
    private readonly IAttendanceService _attendance;
    private readonly BookingDraftProtection _drafts;
    private readonly ILogger<RoomsController> _logger; // Warning lines for refused requests: ids, result names and counts only.

    public RoomsController(IRoomRepository roomRepository, ICurrentStudentService currentStudent, IBookingAccessService access,
        ILogger<RoomsController> logger, BookingDraftProtection drafts, IAttendanceService attendance)
    {
        _roomRepository = roomRepository;
        _currentStudent = currentStudent;
        _access = access;
        _attendance = attendance;
        _drafts = drafts;
        _logger = logger;
    }

    // Book a room (screens 01 to 01g). The search arrives in the query string, so every state has its own address.
    // One model serves both layouts: the mobile and tablet list of free rooms, and the desktop sidebar,
    // toolbar, room columns with their timeline, and the selection bar once a room is selected.
    // With bookingId the page is in edit mode: Change room on Edit booking opened it. The edited booking is
    // left out of the free check and the timeline, and Continue to booking goes back to its edit form.
    public async Task<IActionResult> Index(RoomSearchInput q)
    {
        if (await EditedBookingRefusal(q.BookingId) is IActionResult refusal) return refusal;
        if (!CheckDraft(q.Draft, q.DraftReturn, q.BookingId)) return RedirectToAction("DraftUnavailable", "Bookings", new { bookingId = q.BookingId });
        // "Now" in campus time decides today's date and the default start time.
        var nowUtc = DateTime.UtcNow;
        await _attendance.ProcessDueRelease(nowUtc);
        var campusNow = CampusTimeConversion.TryToConvertToCampusTime(nowUtc);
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
        // Edit mode: the booking being changed does not count against its own room or show as a block.
        RoomSearchBuilder.LeaveOut(matches, q.BookingId);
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
            ContinueHref(q),
            RoomSearchBuilder.ReserveNote(q.BookingId),
            ContinueLabel);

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
            StepText = StepText(q.BookingId),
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
            CarriedFields = RoomSearchBuilder.Only(RoomSearchBuilder.Fields(q), "roomId", "bookingId", "month", "draft", "draftReturn"),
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
            ClearFiltersHref = clearFiltersHref,
            CancelHref = CancelHref(q.BookingId, q.Draft)
        });
    }

    // Filter rooms (mobile and tablet page, screens 01b). It opens with the search from Book a room and its form
    // goes back there (GET /Rooms), so the chosen filters end up in the address like the date and times.
    public async Task<IActionResult> Filters(RoomSearchInput q)
    {
        if (await EditedBookingRefusal(q.BookingId) is IActionResult refusal) return refusal;
        if (!CheckDraft(q.Draft, q.DraftReturn, q.BookingId)) return RedirectToAction("DraftUnavailable", "Bookings", new { bookingId = q.BookingId });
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

    // Room page, mobile and tablet (screen 01f/g and its time and past-date error states): one room with the
    // chosen date and times, the day's timeline and Continue to booking. Desktop has no link to it, but the
    // address works at any width. The page is one GET form, so every state has its own address and nothing is saved.
    // - A plain visit, or a reload after a changed dropdown, cleans the date and times up like Book a room does
    //   and shows no error.
    // - Continue to booking (continue=true) checks the values as sent with the shared validator, then that the
    //   room is free. Problems show here with the values kept; otherwise it goes on to the booking form.
    // - With bookingId (edit mode) the edited booking is left out of the free check and the timeline, so its
    //   own time can be chosen again, and Continue to booking goes back to its edit form.
    public async Task<IActionResult> Details(int id, RoomPageInput q)
    {
        if (await EditedBookingRefusal(q.BookingId) is IActionResult refusal) return refusal;
        if (!CheckDraft(q.Draft, q.DraftReturn, q.BookingId)) return RedirectToAction("DraftUnavailable", "Bookings", new { bookingId = q.BookingId, roomId = q.BookingId == null ? id : (int?)null });
        // Edit time stays with the original room even if a carried link is altered.
        if (_drafts.Read(q.Draft) is { Purpose: "edit-time" } snapshot && snapshot.ToInput().RoomId != id)
            return RedirectToAction("DraftUnavailable", "Bookings", new { roomId = id });
        var nowUtc = DateTime.UtcNow;
        await _attendance.ProcessDueRelease(nowUtc);
        var campusNow = CampusTimeConversion.TryToConvertToCampusTime(nowUtc);
        var today = DateOnly.FromDateTime(campusNow);

        // A date too far ahead to work with counts as unreadable: the page treats it as not sent, so a visit
        // falls back to today and Continue to booking answers "Choose a date." with the blank option.
        q.Date = BookingTimeOptions.Readable(q.Date);

        var errors = new List<BookingTimeError>();
        if (q.Continue)
        {
            errors = BookingTimeValidator.Validate(q.Date, q.Start, q.End, campusNow);
        }
        else
        {
            (q.Date, q.Start, q.End) = BookingTimeOptions.Resolve(q.Date, q.Start, q.End, campusNow);
        }

        // The room with the chosen campus day's bookings. Without a usable date the timeline shows today.
        // An unknown id (also a missing or unreadable one, which binds as 0) is a 404 whatever else was sent.
        var day = q.Date ?? today;
        var (dayStartUtc, dayEndUtc) = CampusTimeConversion.CampusDayTimelineRange(day);
        var room = await _roomRepository.GetRoomWithBookings(id, dayStartUtc, dayEndUtc);
        if (room == null)
        {
            return RoomNotFound(id);
        }
        RoomSearchBuilder.LeaveOut([room], q.BookingId);

        // The chosen time counts as a selection when it passed the checks and is a real range. Then it is
        // compared with the day's bookings, with the same overlap rule as Book a room. This is for display and
        // for stopping early; the repository checks again when the booking is saved.
        (TimeOnly Start, TimeOnly End)? selection = errors.Count == 0 && q.Start is TimeOnly start && q.End is TimeOnly end && end > start
            ? (start, end)
            : null;
        var isFree = selection is (var slotStart, var slotEnd)
            && CampusTimeConversion.TryConvertToUtc(day.ToDateTime(slotStart), out var startUtc)
            && CampusTimeConversion.TryConvertToUtc(day.ToDateTime(slotEnd), out var endUtc)
            && RoomSearchBuilder.IsFree(room, startUtc, endUtc);

        // Valid and free: on to Add booking details, or back to the edit form of the booking whose room is being
        // changed. The date and times go along in both cases, because they may have been changed on this page.
        // A guest signs in first and then comes back to the same form address.
        if (q.Continue && errors.Count == 0 && isFree)
        {
            return LocalRedirect(SignInFirst(BookingHref(q.BookingId,
            [
                new("roomId", room.RoomId.ToString()),
                new("date", BookingTimeOptions.Value(q.Date!.Value)),
                new("start", BookingTimeOptions.Value(q.Start!.Value)),
                new("end", BookingTimeOptions.Value(q.End!.Value)),
                new("draft", q.Draft),
                new("draftReturn", q.DraftReturn)
            ])));
        }

        // The form helpers show what ModelState holds before they look at the model (see Index), so it is reset
        // to the values this page uses. Then each error goes under its field.
        ModelState.Clear();
        ShowInForm(nameof(q.Date), q.Date is DateOnly shownDate ? BookingTimeOptions.Value(shownDate) : "");
        ShowInForm(nameof(q.Start), q.Start is TimeOnly shownStart ? BookingTimeOptions.Value(shownStart) : "");
        ShowInForm(nameof(q.End), q.End is TimeOnly shownEnd ? BookingTimeOptions.Value(shownEnd) : "");
        foreach (var error in errors)
        {
            ModelState.AddModelError(error.Field.ToString(), error.Message);
        }

        // The banner: the date and time problem, or the room being taken at an otherwise valid time.
        // A visit that is not Continue to booking has none.
        var bannerText = errors.Count > 0 ? BookingTimeValidator.Banner(errors)
            : q.Continue ? BookingTimeValidator.RoomUnavailable
            : null;

        // The timeline: this room as the one column, with the Selected block only while the chosen time is free.
        var dateText = BookingDisplay.DateText(day.ToDateTime(TimeOnly.MinValue));
        var roomModel = RoomSearchBuilder.ToRoomModel(room, isFree, Url.Action(nameof(Details), new { id = room.RoomId })!) with
        {
            Blocks = RoomSearchBuilder.ToBlocks(room, day, isFree ? selection : null),
            BlocksLabel = $"{room.Name}, {dateText}"
        };

        // Back to Book a room with what this page holds; Book a room cleans the values up itself.
        var backFields = new List<KeyValuePair<string, string?>>();
        if (q.Date is DateOnly backDate) backFields.Add(new("date", BookingTimeOptions.Value(backDate)));
        if (q.Start is TimeOnly backStart) backFields.Add(new("start", BookingTimeOptions.Value(backStart)));
        if (q.End is TimeOnly backEnd) backFields.Add(new("end", BookingTimeOptions.Value(backEnd)));
        if (q.BookingId is int bookingId) backFields.Add(new("bookingId", bookingId.ToString()));
        if (q.Draft != null)
        {
            backFields.Add(new("draft", q.Draft));
            backFields.Add(new("draftReturn", q.DraftReturn));
        }

        return View(new RoomPageViewModel
        {
            RoomId = room.RoomId,
            Title = $"Room {room.Name}",
            StepText = StepText(q.BookingId),
            Back = new BackLinkModel("Book a room", BookRoomHref(backFields)),
            Banner = bannerText == null ? null : new BannerModel(BannerType.Error, bannerText),
            Location = new InfoListModel(
            [
                new("campus-and-area", room.Campus),
                new("building-and-floor", $"{room.Building} · Floor {room.Floor}"),
                new("seat", $"{room.Capacity} {(room.Capacity == 1 ? "seat" : "seats")}")
            ])
            { Compact = true, Dividers = false },
            Equipment = roomModel.Equipment.Count == 0 ? null : new InfoListModel(
                roomModel.Equipment.Select(item => new InfoRowModel(EquipmentOptions.IconId(item), item)).ToList())
            { Title = "Equipment" },
            Input = q,
            // After a failed Continue to booking the dropdowns keep what was sent: a past date and a time outside
            // the hours stay as options, and a missing value shows the blank option.
            DateOptions = q.Date is DateOnly chosenDate
                ? RoomSearchBuilder.DateOptions(chosenDate, campusNow)
                : RoomSearchBuilder.WithBlank(RoomSearchBuilder.DateOptions(today, campusNow)),
            StartOptions = RoomSearchBuilder.TimeOptions(BookingTimeOptions.StartTimes, q.Start),
            EndOptions = RoomSearchBuilder.TimeOptions(BookingTimeOptions.EndTimes, q.End),
            Timeline = new TimelineGridModel([roomModel], 1) { Dividers = false },
            ContinueLabel = ContinueLabel,
            ReserveNote = RoomSearchBuilder.ReserveNote(q.BookingId),
            CancelHref = CancelHref(q.BookingId, q.Draft)
        });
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
    // While a room is being changed for an existing booking, it goes back to that booking's edit form with the
    // same values, because the day and the times can be changed here too.
    private string ContinueHref(RoomSearchInput q) =>
        SignInFirst(BookingHref(q.BookingId, RoomSearchBuilder.Only(RoomSearchBuilder.Fields(q), "roomId", "date", "start", "end", "draft", "draftReturn")));

    /* Guests can browse rooms but must sign in to book. Their Continue to booking ("Sign in to book room") opens
       Sign in with the booking form as the return address, so the room, date and times are kept and nothing is
       reserved. A signed-in student goes straight to the form. */
    private bool SignedIn => User.Identity?.IsAuthenticated == true;

    private string ContinueLabel => SignedIn ? "Continue to booking" : "Sign in to book room";

    // The booking steps are counted for a signed-in student making a new booking. A guest has not started one yet,
    // and a room change for an existing booking (bookingId) is part of Edit booking, which has no steps.
    private string? StepText(int? bookingId) => SignedIn && bookingId == null ? "Step 1 of 3" : null;

    private string SignInFirst(string bookingHref) =>
        SignedIn ? bookingHref : Url.Action("Login", "Account", new { returnUrl = bookingHref })!;

    // Where Continue to booking leads, from the desktop selection bar and from the room page: Add booking details,
    // or the edit form of the booking whose room is being changed.
    private string BookingHref(int? bookingId, IEnumerable<KeyValuePair<string, string?>> fields) =>
        (bookingId is int id ? Url.Action("Edit", "Bookings", new { id }) : Url.Action("Create", "Bookings")) + QueryString.Create(fields);

    // Cancel on Book a room and the room page: back to the booking form the student came from, as it was.
    // A draft brings the typed values back; an edit without one opens the saved booking. Null on an ordinary visit.
    private string? CancelHref(int? bookingId, string? draft)
    {
        if (bookingId == null && draft == null) return null;

        var values = new RouteValueDictionary();
        if (bookingId is int id) values["id"] = id;
        if (draft != null)
        {
            values["draft"] = draft;
            values["draftReturn"] = "restore";
        }
        return Url.Action(bookingId == null ? "Create" : "Edit", "Bookings", values);
    }

    /* Edit mode is only for the organiser of the edited booking, with the same answers as Edit booking:
       404 for a booking hidden from the student, a campus block or an unknown id, and 403 for a booking they can see
       but do not organise. Guests only reach edit mode through a changed address, so they get 404.
       Without a booking id there is nothing to check, and null lets the page open. */
    private async Task<IActionResult?> EditedBookingRefusal(int? bookingId)
    {
        if (bookingId is not int id) return null;
        if (await _currentStudent.GetStudentId(User) is not int studentId) return BookingNotFound(id);
        var access = (await _access.GetAccess(id, studentId, DateTime.UtcNow)).Access;
        if (access == BookingAccess.Organiser) return null;
        if (access == BookingAccess.Hidden) return BookingNotFound(id);
        _logger.LogWarning("[RoomsController] Access denied as {Access} for the BookingId {BookingId}", access, id);
        return StatusCode(StatusCodes.Status403Forbidden);
    }

    // Log, then answer, as the course's ItemController does. NotFound() has no text, because a text would
    // show in place of the Page not found view.
    private NotFoundResult BookingNotFound(int bookingId)
    {
        _logger.LogWarning("[RoomsController] Booking not found for the BookingId {BookingId}", bookingId);
        return NotFound();
    }

    private NotFoundResult RoomNotFound(int roomId)
    {
        _logger.LogWarning("[RoomsController] Room not found for the RoomId {RoomId}", roomId);
        return NotFound();
    }

    // The room page for one room, with the chosen date and times (and the booking being changed, when there is one).
    private string RoomPageHref(int roomId, RoomSearchInput q) =>
        Url.Action(nameof(Details), new { id = roomId })
        + QueryString.Create(RoomSearchBuilder.Only(RoomSearchBuilder.Fields(q), "date", "start", "end", "bookingId", "draft", "draftReturn"));

    // A draft return marker makes a lost payload distinguishable from an ordinary room-search visit.
    // The draft must also belong to this journey: one taken on Edit booking only travels with its own
    // booking id, and one from Add booking details only without a booking id.
    private bool CheckDraft(string? draft, string? draftReturn, int? bookingId)
    {
        if (draft == null && draftReturn == null) return true;
        Response.Headers.CacheControl = "no-store";
        return draftReturn == "selection" && _drafts.Read(draft) is { } snapshot && snapshot.IsFor(bookingId);
    }
}
