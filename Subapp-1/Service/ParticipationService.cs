using RoomBooking.DAL;
using RoomBooking.Models;

namespace RoomBooking.Service;

public class ParticipationService : IParticipationService
{
    private readonly IBookingRepository _bookingDb;
    private readonly IParticipantRepository _participantDb;
    private readonly IStudentRepository _studentDb;
    private readonly IEndingService _ending;

    public ParticipationService(
        IBookingRepository bookingDb,
        IParticipantRepository participantDb,
        IStudentRepository studentDb,
        IEndingService ending)
    {
        _bookingDb = bookingDb;
        _participantDb = participantDb;
        _studentDb = studentDb;
        _ending = ending;
    }

    //A student's invitations that can still be answered, soonest first, for the My bookings tab and the Dashboard.
    //Expired ones are only left out here: reading never removes anything.
    public async Task<IEnumerable<BookingParticipant>> GetActiveInvitations(int studentId, DateTime nowUtc, string? search = null, DateTime? fromUtc = null, DateTime? toUtc = null)
    {
        await _ending.ProcessDueReleases(nowUtc);
        var invitations = await _participantDb.GetInvitationsForStudent(studentId, search, fromUtc, toUtc);
        return invitations.Where(p => !ParticipationRules.IsExpiredInvitation(p, p.Booking, nowUtc)).ToList();
    }

    public async Task<ResultsFromParticipation> TryJoinOrRejoin(int bookingId, int studentId, DateTime nowUtc)
    {
        await using var transaction = await _participantDb.StartTransaction();
        await _ending.ProcessDueReleasesInTransaction(nowUtc);

        var booking = await _bookingDb.FindBookingById(bookingId);
        if (booking == null || booking.Type != BookingType.StudentBooking)
            return ResultsFromParticipation.BookingNotFound;

        var existing = await _participantDb.FindParticipation(bookingId, studentId);
        if (!await _ending.EnsureActiveInTransaction(bookingId, nowUtc))
        {
            await transaction.CommitAsync();
            return booking.Visibility == BookingVisibility.Public || existing != null
                ? ResultsFromParticipation.BookingClosed
                : ResultsFromParticipation.BookingNotFound;
        }

        if (booking.Visibility != BookingVisibility.Public && existing == null)
            return ResultsFromParticipation.BookingNotFound;

        if (existing?.Status == ParticipantStatus.Invited)
        {
            if (ParticipationRules.IsExpiredInvitation(existing, booking, nowUtc))
            {
                await _participantDb.RemoveParticipation(existing);
                await transaction.CommitAsync();
                return ResultsFromParticipation.InvitationExpired;
            }

            return ResultsFromParticipation.InvitationPending;
        }

        if (existing?.Status == ParticipantStatus.Joined)
            return ResultsFromParticipation.AlreadyMember;

        if (await _participantDb.HasJoinedOverlappingBooking(
                studentId, bookingId, booking.StartUtc, booking.EarlyEndedUtc ?? booking.EndUtc, nowUtc))
            return ResultsFromParticipation.Conflict;

        var participants = (await _participantDb.GetParticipantsForBooking(bookingId)).ToList();
        var expiredIds = participants
            .Where(p => ParticipationRules.IsExpiredInvitation(p, booking, nowUtc))
            .Select(p => p.BookingParticipantId)
            .ToList();
        await _participantDb.RemoveParticipationsById(expiredIds);

        if (participants.Count(p =>
                !expiredIds.Contains(p.BookingParticipantId) &&
                ParticipationRules.HoldsSeat(p, booking, nowUtc)) >= booking.Room.Capacity)
        {
            await transaction.CommitAsync();
            return ResultsFromParticipation.Full;
        }

        if (existing is null)
        {
            await _participantDb.AddParticipation(new BookingParticipant
            {
                BookingId = bookingId,
                StudentId = studentId,
                Status = ParticipantStatus.Joined,
                JoinedUtc = nowUtc
            });
            await transaction.CommitAsync();
            return ResultsFromParticipation.Joined;
        }

        await _participantDb.MarkJoined(existing, nowUtc);
        await transaction.CommitAsync();
        return ResultsFromParticipation.Rejoined;
    }

    //The organiser invites a registered student by email (spec 05, D02). The invitation reserves a seat until it expires.
    //Everything runs in one transaction, so two invitations cannot both take the last seat.
    public async Task<ResultsFromParticipation> TryInviteStudent(int bookingId, int organiserStudentId, string email, DateTime nowUtc)
    {
        await using var transaction = await _participantDb.StartTransaction();
        await _ending.ProcessDueReleasesInTransaction(nowUtc);

        var booking = await _bookingDb.FindBookingById(bookingId); //Includes the room, for its capacity.
        if (booking == null || booking.Type != BookingType.StudentBooking) return ResultsFromParticipation.BookingNotFound;

        if (booking.OrganiserStudentId != organiserStudentId)
        {
            //A Public booking is visible to every signed-in student, and a Private one only to its members and invitees.
            //A student who cannot see it must not learn it exists (404). One who can see it may still not invite (access denied).
            if (booking.Visibility == BookingVisibility.Public) return ResultsFromParticipation.AccessDenied;
            var callerRow = await _participantDb.FindParticipation(bookingId, organiserStudentId);
            return callerRow == null ? ResultsFromParticipation.BookingNotFound : ResultsFromParticipation.AccessDenied;
        }

        if (!await _ending.EnsureActiveInTransaction(bookingId, nowUtc))
        {
            await transaction.CommitAsync();
            return ResultsFromParticipation.BookingClosed;
        }

        var student = await _studentDb.FindStudentByEmail(email);
        if (student == null) return ResultsFromParticipation.StudentNotFound;

        //Remove invitations that have run out first, so their seats are free and those students can be invited again.
        var participants = await _participantDb.GetParticipantsForBooking(bookingId);
        var expiredIds = participants.Where(p => ParticipationRules.IsExpiredInvitation(p, booking, nowUtc))
            .Select(p => p.BookingParticipantId).ToList();
        await _participantDb.RemoveParticipationsById(expiredIds);
        var current = participants.Where(p => !expiredIds.Contains(p.BookingParticipantId)).ToList();

        var existing = current.FirstOrDefault(p => p.StudentId == student.StudentId);
        if (existing?.Status == ParticipantStatus.Invited) return ResultsFromParticipation.AlreadyInvited;
        if (existing != null) return ResultsFromParticipation.AlreadyMember; //Any other row is a membership. Former members get their own result once check-outs exist (S05T02).

        var seatsTaken = current.Count(p => ParticipationRules.HoldsSeat(p, booking, nowUtc));
        if (seatsTaken >= booking.Room.Capacity) return ResultsFromParticipation.Full;

        await _participantDb.AddParticipation(new BookingParticipant
        {
            BookingId = bookingId,
            StudentId = student.StudentId,
            Status = ParticipantStatus.Invited,
            InvitedUtc = nowUtc
        });
        await transaction.CommitAsync();
        return ResultsFromParticipation.Invited;
    }

    //The invitee accepts (spec 05, D02). The row becomes a membership and keeps the seat it already holds, so seats are not counted again.
    //The row is looked up by the signed-in student, so nobody can accept someone else's invitation.
    public async Task<ResultsFromParticipation> TryAcceptInvitation(int bookingId, int studentId, DateTime nowUtc)
    {
        await using var transaction = await _participantDb.StartTransaction();
        await _ending.ProcessDueReleasesInTransaction(nowUtc);

        var booking = await _bookingDb.FindBookingById(bookingId);
        if (booking == null || booking.Type != BookingType.StudentBooking) return ResultsFromParticipation.BookingNotFound;

        if (!await _ending.EnsureActiveInTransaction(bookingId, nowUtc))
        {
            await transaction.CommitAsync();
            return ResultsFromParticipation.BookingClosed;
        }

        var invitation = await _participantDb.FindParticipation(bookingId, studentId);
        if (invitation == null) return ResultsFromParticipation.InvitationNotFound;
        if (invitation.Status != ParticipantStatus.Invited) return ResultsFromParticipation.AlreadyMember; //Only an invitation can be accepted. A repeated Accept changes nothing.

        if (ParticipationRules.IsExpiredInvitation(invitation, booking, nowUtc))
        {
            await _participantDb.RemoveParticipation(invitation); //Frees the seat and allows a new invitation later.
            await transaction.CommitAsync();
            return ResultsFromParticipation.InvitationExpired;
        }

        if (await _participantDb.HasJoinedOverlappingBooking(studentId, bookingId, booking.StartUtc, booking.EndUtc, nowUtc))
            return ResultsFromParticipation.Conflict;

        await _participantDb.MarkJoined(invitation, nowUtc); // Participant accepting an invitation, updates status to Joined and the JoinedUtc timestamp is set to nowUtc.
        await transaction.CommitAsync();
        return ResultsFromParticipation.Accepted;
    }

    //The invitee declines (spec 05, D02). The pending row is deleted, which frees its seat and allows a later invitation.
    public async Task<ResultsFromParticipation> TryDeclineInvitation(int bookingId, int studentId, DateTime nowUtc)
    {
        await using var transaction = await _participantDb.StartTransaction();
        await _ending.ProcessDueReleasesInTransaction(nowUtc);

        var booking = await _bookingDb.FindBookingById(bookingId);
        if (booking == null || booking.Type != BookingType.StudentBooking) return ResultsFromParticipation.BookingNotFound;

        if (!await _ending.EnsureActiveInTransaction(bookingId, nowUtc))
        {
            await transaction.CommitAsync();
            return ResultsFromParticipation.BookingClosed;
        }

        var invitation = await _participantDb.FindParticipation(bookingId, studentId);
        if (invitation == null) return ResultsFromParticipation.InvitationNotFound;
        if (invitation.Status != ParticipantStatus.Invited) return ResultsFromParticipation.AlreadyMember; //Members leave with Check out, not Decline.

        var expired = ParticipationRules.IsExpiredInvitation(invitation, booking, nowUtc);
        await _participantDb.RemoveParticipation(invitation); //Removed either way. The result tells the student if it had already expired (D13).
        await transaction.CommitAsync();
        return expired ? ResultsFromParticipation.InvitationExpired : ResultsFromParticipation.Declined;
    }
}
