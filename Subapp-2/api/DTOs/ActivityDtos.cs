using Microsoft.AspNetCore.Mvc;
using RoomBooking.Helpers;
using RoomBooking.Models;

namespace RoomBooking.DTOs;

/* GET /api/activities: Join a room's date and times, plus its filters. The date and times arrive as text, and the
   controller checks them with the room search's rules. There's no bookingId, because Change room only searches rooms. */
public class ActivitySearchQuery
{
    [FromQuery(Name = "date")] public string? Date { get; set; }
    [FromQuery(Name = "start")] public string? Start { get; set; }
    [FromQuery(Name = "end")] public string? End { get; set; }
    [FromQuery(Name = "campus")] public string? Campus { get; set; }
    [FromQuery(Name = "building")] public string? Building { get; set; }
    [FromQuery(Name = "floor")] public int? Floor { get; set; }
    [FromQuery(Name = "minSeats")] public int? MinSeats { get; set; }
    [FromQuery(Name = "equipment")] public List<string> Equipment { get; set; } = [];
    [FromQuery(Name = "programme")] public string? Programme { get; set; }
    [FromQuery(Name = "course")] public string? Course { get; set; }
}

// GET /api/activities: the Public activities that overlap the chosen window, soonest first.
public class ActivitySearchResponse
{
    public required IReadOnlyList<ActivityListItem> Activities { get; set; }
}

/* One card in Join a room. As in Subapp 1, it names no organiser and shows no members, chat or description.
   SeatsReserved counts the members and the invitations that still hold a seat, with the organiser counted once.
   IsMember is true when the student organises the booking or is or was a member, and the card then opens the booking
   page instead of the preview. */
public class ActivityListItem
{
    public required int BookingId { get; set; }
    public required string Title { get; set; }
    public required string RoomName { get; set; }
    public required string Campus { get; set; }
    public required string Building { get; set; }
    public required int Floor { get; set; }
    public required DateTime StartUtc { get; set; }
    public required DateTime EndUtc { get; set; }
    public required string? ActivityProgramme { get; set; }
    public required string? CourseCode { get; set; }
    public required int SeatsReserved { get; set; }
    public required int Capacity { get; set; }
    public required bool IsMember { get; set; }
}

/* GET /api/activities/{id}: the activity preview, with a card's details. Status says whether the activity can still be
   joined. While it's Open, the student's own place decides the page, as in Subapp 1: the booking page for Joined and
   CheckedOut, and the invitation preview for Invited. An ended or released activity shows the closed page whatever the
   student's place. OrganiserName is only sent to an invited student, for the invitation preview, and null then means
   the organiser has deleted their account. */
public class ActivityPreviewResponse
{
    public required int BookingId { get; set; }
    public required string Title { get; set; }
    public required string RoomName { get; set; }
    public required string Campus { get; set; }
    public required string Building { get; set; }
    public required int Floor { get; set; }
    public required DateTime StartUtc { get; set; }
    public required DateTime EndUtc { get; set; }
    public required string? ActivityProgramme { get; set; }
    public required string? CourseCode { get; set; }
    public required int SeatsReserved { get; set; }
    public required int Capacity { get; set; }
    public required bool IsFull { get; set; }
    public required BookingStatus Status { get; set; }
    public required ParticipantStatus? StudentStatus { get; set; }
    public required string? OrganiserName { get; set; }
}
