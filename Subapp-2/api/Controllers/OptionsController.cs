using Microsoft.AspNetCore.Mvc;
using RoomBooking.DTOs;
using RoomBooking.Helpers;

namespace RoomBooking.Controllers;

/* The lists the client's forms offer, so the client keeps no copies of them (API contract). No token needed.
The room, location and activity options join this controller with the room endpoints. */
[ApiController]
[Route("api/options")]
public class OptionsController : ApiControllerBase
{
    // The registration and profile forms: the programmes with the labels the forms show, and the graduation years.
    [HttpGet("profile")]
    public ProfileOptionsResponse Profile() => new()
    {
        Programmes = StudentProfileOptions.Programmes
            .Select(programme => new OptionItem { Value = programme, Label = StudentProfileOptions.DisplayLabel(programme) })
            .ToList(),
        GraduationYears = StudentProfileOptions.GraduationYears
    };
}
