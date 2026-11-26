using Microsoft.AspNetCore.Mvc;
using RoomBooking.DAL;
using RoomBooking.Models;
using RoomBooking.Service;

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

/* The fields of Add booking details and Edit booking. Every field may be missing: the controller checks them all in
   one pass with Subapp 1's messages, so none is marked required. The date is a campus date, and the times campus
   times from the 30-minute lists, which the API converts to UTC. */
public class BookingDetailsRequest
{
    public int RoomId { get; set; }
    public string? Title { get; set; }
    public string? Description { get; set; }
    public DateOnly? Date { get; set; }
    public TimeOnly? Start { get; set; }
    public TimeOnly? End { get; set; }
    public BookingVisibility? Visibility { get; set; }
    public string? ActivityProgramme { get; set; }
    public string? CourseCode { get; set; }
}

// POST /api/bookings and /api/bookings/check: the details, plus the students to invite. Null counts as no invitees.
public class NewBookingRequest : BookingDetailsRequest
{
    public List<string>? Invitees { get; set; }
}

// The answer to POST /api/bookings: the new booking's id. The Location header gives its address.
public class BookingCreatedResponse
{
    public required int BookingId { get; set; }
}

/* The answer to POST /api/bookings/{id}/join (Joined, Rejoined or AlreadyMember) and to Accept invitation (Accepted or
   AlreadyMember). Subapp 1 opens the booking page for each, with its own notice. */
public class ParticipationResponse
{
    public required ResultsFromParticipation Result { get; set; }
}

/* GET /api/bookings/{id}/members: the booking page's Members tab. SeatsReserved counts the members and the invitations
   that still hold a seat, as in Subapp 1's "3 of 6 seats reserved". Members are the joined members: the organiser
   first, then in the order they joined. Invited are the invitations that still hold a seat, in the order they were
   sent. CanInvite shows Invite students: the organiser, until the booking ends. */
public class BookingMembersResponse
{
    public required int SeatsReserved { get; set; }
    public required int Capacity { get; set; }
    public required IReadOnlyList<BookingMember> Members { get; set; }
    public required IReadOnlyList<BookingInvitee> Invited { get; set; }
    public required bool CanInvite { get; set; }
}

// A joined member. IsYou marks the student's own row, which Subapp 1 labels "Organiser · You" or "You".
public class BookingMember
{
    public required string Name { get; set; }
    public required BookingRole Role { get; set; }
    public required bool IsYou { get; set; }
}

// An invitation that still holds a seat, which Subapp 1 shows as "Seat reserved" and "Pending".
public class BookingInvitee
{
    public required string Name { get; set; }
}

/* POST /api/bookings/invitees/check: Add under Invite students on the booking form. Invitees is the list so far with the
   typed email last. Null counts as an empty list. */
public class InviteeCheckRequest
{
    public int RoomId { get; set; }
    public List<string>? Invitees { get; set; }
}

// The answer to the invitee check: each email as checked, without spaces around it, with the student's name.
public class InviteeCheckResponse
{
    public required IReadOnlyList<CheckedInvitee> Invitees { get; set; }
}

// A student on the booking form's list, for the list and Review booking.
public class CheckedInvitee
{
    public required string Email { get; set; }
    public required string Name { get; set; }
}

/* POST /api/bookings/{id}/invitations: Invite students on the Members tab. Email isn't required here: the controller
   checks it, so an empty one gets Subapp 1's message. */
public class InvitationRequest
{
    public string? Email { get; set; }
}

/* GET /api/bookings/invitees/suggestions: the typed text, and the booking form's list (added, one each) or the
   Members tab's booking. */
public class InviteeSuggestionsQuery
{
    [FromQuery(Name = "q")] public string? Q { get; set; }
    [FromQuery(Name = "bookingId")] public int? BookingId { get; set; }
    [FromQuery(Name = "added")] public List<string>? Added { get; set; }
}

// The suggestion menu: at most 5 students, sorted by email.
public class InviteeSuggestionsResponse
{
    public required IReadOnlyList<SuggestedStudent> Students { get; set; }
}

// A suggested student. Choosing one only fills in the email.
public class SuggestedStudent
{
    public required string Name { get; set; }
    public required string Email { get; set; }
}
