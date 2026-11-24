using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RoomBooking.DAL;
using RoomBooking.DTOs;
using RoomBooking.Helpers;
using RoomBooking.Models;
using RoomBooking.Service;

namespace RoomBooking.Controllers;

/* The invited student's own invitations (spec 06, the API contract's Invitations section): the invitation list, Accept
   invitation and Decline invitation. The invitation preview is GET /api/activities/{id}. ParticipationService looks
   each invitation up by the signed-in student, so nobody can answer someone else's. The organiser's side, Invite
   students with the invitee check and the suggestions, is in BookingsController. */
[ApiController]
[Route("api")]
[Authorize]
public class InvitationsController : ApiControllerBase
{
    private readonly IParticipationService _participation;
    private readonly IBookingRepository _bookings; // How a closed booking ended, for bookingStatus.
    private readonly ICurrentStudentService _currentStudent;
    private readonly ILogger<InvitationsController> _logger;

    public InvitationsController(IParticipationService participation, IBookingRepository bookings,
        ICurrentStudentService currentStudent, ILogger<InvitationsController> logger)
    {
        _participation = participation;
        _bookings = bookings;
        _currentStudent = currentStudent;
        _logger = logger;
    }

    /* The My bookings Invitations tab and the Dashboard's invitations: the ones that can still be answered, soonest
       first. search matches the title or the room name. GetActiveInvitations saves a due release first, which removes
       the invitations of a booking that has just been released. */
    [HttpGet("invitations")]
    public async Task<ActionResult<InvitationListResponse>> GetInvitations([FromQuery] InvitationsQuery query)
    {
        if (await _currentStudent.GetStudentId(User) is not int studentId)
            return Unauthorized();

        var invitations = await _participation.GetActiveInvitations(studentId, DateTime.UtcNow, query.Search);
        return new InvitationListResponse { Invitations = invitations.Select(ToCard).ToList() };
    }

    /* Accept invitation on the invitation preview. In one transaction, TryAcceptInvitation saves a due release, refuses
       an ended booking, removes an invitation that has run out and checks the student's other bookings at that time.
       The invitation's seat becomes the member's, so the seats aren't counted again. Accepted and AlreadyMember answer
       200, because Subapp 1 opens the booking page for both. */
    [HttpPost("bookings/{id:int}/invitation/accept")]
    public async Task<ActionResult<ParticipationResponse>> AcceptInvitation(int id)
    {
        if (await _currentStudent.GetStudentId(User) is not int studentId)
            return Unauthorized();

        var nowUtc = DateTime.UtcNow;
        var result = await _participation.TryAcceptInvitation(id, studentId, nowUtc);
        if (result is ResultsFromParticipation.Accepted or ResultsFromParticipation.AlreadyMember)
            return new ParticipationResponse { Result = result };
        if (result is ResultsFromParticipation.Conflict or ResultsFromParticipation.InvitationExpired or ResultsFromParticipation.BookingClosed)
            _logger.LogWarning("[InvitationsController] Accept refused with the result {Result} for the BookingId {BookingId}", result, id);
        return await InvitationRefused(id, result, nowUtc);
    }

    /* Decline invitation, from the preview's dialog, the Dashboard or the Invitations tab. It removes the invitation,
       which frees the seat, and the organiser can invite the student again. One that had already run out is removed
       too, but answers 409 InvitationExpired, so the student isn't told it was declined. */
    [HttpDelete("bookings/{id:int}/invitation")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> DeclineInvitation(int id)
    {
        if (await _currentStudent.GetStudentId(User) is not int studentId)
            return Unauthorized();

        var nowUtc = DateTime.UtcNow;
        var result = await _participation.TryDeclineInvitation(id, studentId, nowUtc);
        if (result == ResultsFromParticipation.Declined)
            return NoContent();
        // AlreadyMember isn't logged: Subapp 1 opens the booking page for a student who has already accepted.
        if (result is ResultsFromParticipation.InvitationExpired or ResultsFromParticipation.BookingClosed)
            _logger.LogWarning("[InvitationsController] Decline refused with the result {Result} for the BookingId {BookingId}", result, id);
        return await InvitationRefused(id, result, nowUtc);
    }

    /* A refused accept or decline. A missing invitation or booking is 404 with its own log line, as in Subapp 1. A
       closed booking also gives bookingStatus, Ended or Released, as the activity preview's status does, so the client
       can show the right page. */
    private async Task<ObjectResult> InvitationRefused(int id, ResultsFromParticipation result, DateTime nowUtc)
    {
        if (result is ResultsFromParticipation.InvitationNotFound or ResultsFromParticipation.BookingNotFound)
            _logger.LogWarning("[InvitationsController] Invitation not found for the BookingId {BookingId}", id);

        var refusal = Refused(result); // Conflict, InvitationExpired, AlreadyMember and BookingClosed: 409. Not found: 404
        if (result == ResultsFromParticipation.BookingClosed && await _bookings.FindBookingById(id) is Booking booking)
            ((ProblemDetails)refusal.Value!).Extensions["bookingStatus"] = BookingStatusRules.StatusOf(booking, nowUtc).ToString();
        return refusal;
    }

    // An invitation card, with what the Decline dialog needs. EndUtc is the planned end, as on Subapp 1's card.
    private static InvitationCard ToCard(BookingParticipant invitation) => new()
    {
        BookingId = invitation.BookingId,
        Title = invitation.Booking.Title,
        OrganiserName = invitation.Booking.OrganiserStudent?.Name,
        RoomName = invitation.Booking.Room.Name,
        Campus = invitation.Booking.Room.Campus,
        StartUtc = invitation.Booking.StartUtc,
        EndUtc = invitation.Booking.EndUtc
    };
}
