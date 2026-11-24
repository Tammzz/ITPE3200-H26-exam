using Microsoft.AspNetCore.Mvc;

namespace RoomBooking.DTOs;

// GET /api/invitations: the search, which matches the title or the room name.
public class InvitationsQuery
{
    [FromQuery(Name = "search")] public string? Search { get; set; }
}

// GET /api/invitations: the invitations that can still be answered, soonest first.
public class InvitationListResponse
{
    public required IReadOnlyList<InvitationCard> Invitations { get; set; }
}

/* An invitation on the My bookings Invitations tab or the Dashboard, with what the Decline dialog needs.
   OrganiserName is null when the organiser has deleted their account, which the client shows as "Deleted user". */
public class InvitationCard
{
    public required int BookingId { get; set; }
    public required string Title { get; set; }
    public required string? OrganiserName { get; set; }
    public required string RoomName { get; set; }
    public required string Campus { get; set; }
    public required DateTime StartUtc { get; set; }
    public required DateTime EndUtc { get; set; }
}
