using Microsoft.AspNetCore.Mvc;
using RoomBooking.DAL;
using RoomBooking.Models;

namespace RoomBooking.DTOs;

/* GET /api/bookings: My bookings' Upcoming tab (the default) or Past tab, with an optional search. A tab that isn't one
   of the two gets ASP.NET's 400 InvalidFields. */
public class MyBookingsQuery
{
    [FromQuery(Name = "tab")] public BookingTab Tab { get; set; } = BookingTab.Upcoming;
    [FromQuery(Name = "search")] public string? Search { get; set; }
}

public class BookingListResponse
{
    public required IReadOnlyList<BookingListItem> Bookings { get; set; }
}

// A booking in My bookings: what its card shows. EndUtc is the planned end, as on Subapp 1's card.
public class BookingListItem
{
    public required int BookingId { get; set; }
    public required string Title { get; set; }
    public required string RoomName { get; set; }
    public required string Campus { get; set; }
    public required DateTime StartUtc { get; set; }
    public required DateTime EndUtc { get; set; }
}

/* GET /api/bookings/{id}: the booking page's Overview, the confirmation and the edit form's starting values.
   The flags follow Subapp 1's rules, so the client shows the same buttons. EndUtc is the planned end.
   OrganiserName is null when the organiser has deleted their account. */
public class BookingResponse
{
    public required int BookingId { get; set; }
    public required string Title { get; set; }
    public required string? Description { get; set; }
    public required DateTime StartUtc { get; set; }
    public required DateTime EndUtc { get; set; }
    public required BookingVisibility Visibility { get; set; }
    public required string? ActivityProgramme { get; set; }
    public required string? CourseCode { get; set; }
    public required string? OrganiserName { get; set; }
    public required BookingRoom Room { get; set; }
    public required BookingRole Access { get; set; }
    public required bool CanEdit { get; set; }
    public required bool RoomAndTimeLocked { get; set; }
    public required bool CanCancel { get; set; }
    public required bool CanEnd { get; set; }
}

// The booking's room. FloorPlan names the map in the client's maps folder, or is null for a room without one.
public class BookingRoom
{
    public required int RoomId { get; set; }
    public required string Name { get; set; }
    public required string Campus { get; set; }
    public required string Building { get; set; }
    public required int Floor { get; set; }
    public required int Capacity { get; set; }
    public required IReadOnlyList<string> Equipment { get; set; }
    public required string? FloorPlan { get; set; }
}

// The student's place in a booking they may open.
public enum BookingRole
{
    Organiser,
    Member
}
