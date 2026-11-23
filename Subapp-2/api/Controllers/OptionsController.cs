using Microsoft.AspNetCore.Mvc;
using RoomBooking.DAL;
using RoomBooking.DTOs;
using RoomBooking.Helpers;

namespace RoomBooking.Controllers;

/* The lists the client's forms offer, so the client keeps no copies of them (API contract). No token needed. */
[ApiController]
[Route("api/options")]
public class OptionsController : ApiControllerBase
{
    private readonly IRoomRepository _rooms;

    public OptionsController(IRoomRepository rooms)
    {
        _rooms = rooms;
    }

    // The registration and profile forms: the programmes with the labels the forms show, and the graduation years.
    [HttpGet("profile")]
    public ProfileOptionsResponse GetProfileOptions() => new()
    {
        Programmes = StudentProfileOptions.Programmes
            .Select(programme => new OptionItem { Value = programme, Label = StudentProfileOptions.DisplayLabel(programme) })
            .ToList(),
        GraduationYears = StudentProfileOptions.GraduationYears
    };

    /* Book a room, the room page and the booking form: today and the first-visit selection in campus time, how many
       dates the Date dropdown offers, the 30-minute start and end times, the Minimum seats choices and the equipment. */
    [HttpGet("rooms")]
    public RoomOptionsResponse GetRoomOptions()
    {
        var campusNow = CampusTimeConversion.TryToConvertToCampusTime(DateTime.UtcNow);
        var (date, start, end) = BookingTimeOptions.DefaultSelection(campusNow);
        return new()
        {
            Today = DateOnly.FromDateTime(campusNow),
            DefaultSelection = new() { Date = date, Start = start, End = end },
            DateOptionDays = SearchOptions.DateOptionDays,
            StartTimes = BookingTimeOptions.StartTimes,
            EndTimes = BookingTimeOptions.EndTimes,
            MinimumSeats = SearchOptions.MinimumSeats,
            Equipment = EquipmentOptions.All
        };
    }

    /* Every campus with its buildings and their floors, for the Campus, Building and Floor dropdowns, in one answer
       so the client needs no extra requests. One query for all rooms, grouped here, in alphabetical order like
       Subapp 1's dropdowns, with the floors in number order. */
    [HttpGet("locations")]
    public async Task<LocationOptionsResponse> GetLocationOptions()
    {
        var rooms = await _rooms.GetAllRooms();
        var campuses = rooms
            .GroupBy(room => room.Campus)
            .OrderBy(campus => campus.Key, StringComparer.Ordinal)
            .Select(campus => new CampusOption
            {
                Name = campus.Key,
                Buildings = campus
                    .GroupBy(room => room.Building)
                    .OrderBy(building => building.Key, StringComparer.Ordinal)
                    .Select(building => new BuildingOption
                    {
                        Name = building.Key,
                        Floors = building.Select(room => room.Floor).Distinct().Order().ToList()
                    })
                    .ToList()
            })
            .ToList();
        return new() { Campuses = campuses };
    }

    // The activity fields on the booking form and the Join a room filters: Join a room's first window, and each
    // programme with its label and its own courses.
    [HttpGet("activities")]
    public ActivityOptionsResponse GetActivityOptions()
    {
        var (date, start, end) = SearchOptions.ActivityWindow(CampusTimeConversion.TryToConvertToCampusTime(DateTime.UtcNow));
        return new()
        {
            DefaultWindow = new() { Date = date, Start = start, End = end },
            Programmes = ActivityOptions.Programmes.Select(programme => new ProgrammeOption
            {
                Value = programme,
                Label = StudentProfileOptions.DisplayLabel(programme),
                Courses = ActivityOptions.CoursesFor(programme).Select(c => new CourseOption { Code = c.Code, Name = c.Name }).ToList()
            }).ToList()
        };
    }
}
