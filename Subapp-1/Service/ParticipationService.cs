using RoomBooking.DAL;
using RoomBooking.Models;

namespace RoomBooking.Service;

public class ParticipationService : IParticipationService
{
    private readonly IBookingRepository _bookingDb;
    private readonly IParticipantRepository _participantDb;
    private readonly IStudentRepository _studentDb;
    private readonly IAttendanceService _attendance;

    public ParticipationService(IBookingRepository bookingDb, IParticipantRepository participantDb,
        IStudentRepository studentDb, IAttendanceService attendance)
    {
        _bookingDb = bookingDb;
        _participantDb = participantDb;
        _studentDb = studentDb;
        _attendance = attendance;
    }

    //A student's invitations that can still be answered, soonest first, for the My bookings tab and the Dashboard.
    //Expired ones are only left out here. The due-release check first saves any ending that is due, which removes that booking's pending invitations.
    public async Task<IEnumerable<BookingParticipant>> GetActiveInvitations(int studentId, DateTime nowUtc, string? search = null, DateTime? fromUtc = null, DateTime? toUtc = null)
    {
        await _attendance.ProcessDueRelease(nowUtc);
        var invitations = await _participantDb.GetInvitationsForStudent(studentId, search, fromUtc, toUtc);
        return invitations.Where(p => !ParticipationRules.IsExpiredInvitation(p, p.Booking, nowUtc)).ToList();
    }

    //The organiser invites a registered student by email (spec 05, D02). The invitation reserves a seat until it expires.
    //Everything runs in one transaction, so two invitations cannot both take the last seat.
    public async Task<ResultsFromParticipation> TryInviteStudent(int bookingId, int organiserStudentId, string email, DateTime nowUtc)
    {
        await using var transaction = await _participantDb.StartTransaction();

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

        if (await _attendance.ProcessDueReleaseInTransaction(bookingId, nowUtc))
        {
            await transaction.CommitAsync();
            return ResultsFromParticipation.BookingClosed;
        }

        if (!ParticipationRules.IsOpen(booking, nowUtc)) return ResultsFromParticipation.BookingClosed;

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
        if (existing != null) return ResultsFromParticipation.AlreadyMember; //Joined or CheckedOut. A former member cannot be invited again and uses Rejoin instead (D18).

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

    /* Student suggestions under Invite students (D21): students whose email starts with the typed text, at most 5, sorted by email.
    Leaves out the signed-in student and the emails already on the form's list. With a booking (the Members tab), only its organiser
    gets suggestions while it is open, and the students an invitation would refuse are left out too: joined and checked-out members,
    and invitations that have not expired. It only reads, so it saves no due release. Invite still refuses a booking that should
    have been released. */
    public async Task<IReadOnlyList<StudentSuggestion>> SuggestInvitees(int studentId, int? bookingId, string? text,
        IReadOnlyCollection<string> addedEmails, DateTime nowUtc)
    {
        var emailStart = text?.Trim() ?? "";
        if (emailStart.Length < ParticipationRules.SuggestionMinLength) return [];

        var excludedIds = new List<int> { studentId };
        if (bookingId is int id)
        {
            var booking = await _bookingDb.FindBookingById(id);
            //A missing booking, someone else's, a campus block (no organiser) or an ended one gets no suggestions, not an error.
            if (booking == null || booking.OrganiserStudentId != studentId || !ParticipationRules.IsOpen(booking, nowUtc))
                return [];

            var participants = await _participantDb.GetParticipantsForBooking(id);
            excludedIds.AddRange(participants
                .Where(p => !ParticipationRules.IsExpiredInvitation(p, booking, nowUtc))
                .Select(p => p.StudentId).OfType<int>()); //Rows of deleted accounts have no student, so they drop out here.
        }

        return await _studentDb.FindStudentsByEmailStart(emailStart, excludedIds, addedEmails, ParticipationRules.SuggestionLimit);
    }

    //The invitee accepts (spec 05, D02). The row becomes a membership and keeps the seat it already holds, so seats are not counted again.
    //The row is looked up by the signed-in student, so nobody can accept someone else's invitation.
    public async Task<ResultsFromParticipation> TryAcceptInvitation(int bookingId, int studentId, DateTime nowUtc)
    {
        await using var transaction = await _participantDb.StartTransaction();

        var booking = await _bookingDb.FindBookingById(bookingId);
        if (booking == null || booking.Type != BookingType.StudentBooking) return ResultsFromParticipation.BookingNotFound;

        var invitation = await _participantDb.FindParticipation(bookingId, studentId);
        if (invitation == null) return ResultsFromParticipation.InvitationNotFound;
        if (invitation.Status != ParticipantStatus.Invited) return ResultsFromParticipation.AlreadyMember; //Only an invitation can be accepted. A repeated Accept changes nothing.

        if (await _attendance.ProcessDueReleaseInTransaction(bookingId, nowUtc))
        {
            await transaction.CommitAsync();
            return ResultsFromParticipation.BookingClosed;
        }

        if (!ParticipationRules.IsOpen(booking, nowUtc)) return ResultsFromParticipation.BookingClosed;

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

        var booking = await _bookingDb.FindBookingById(bookingId);
        if (booking == null || booking.Type != BookingType.StudentBooking) return ResultsFromParticipation.BookingNotFound;

        var invitation = await _participantDb.FindParticipation(bookingId, studentId);
        if (invitation == null) return ResultsFromParticipation.InvitationNotFound;
        if (invitation.Status != ParticipantStatus.Invited) return ResultsFromParticipation.AlreadyMember; //Members leave with Check out, not Decline.

        if (await _attendance.ProcessDueReleaseInTransaction(bookingId, nowUtc))
        {
            await transaction.CommitAsync();
            return ResultsFromParticipation.BookingClosed;
        }

        var expired = ParticipationRules.IsExpiredInvitation(invitation, booking, nowUtc);
        await _participantDb.RemoveParticipation(invitation); //Removed either way. The result tells the student if it had already expired (D13).
        await transaction.CommitAsync();
        return expired ? ResultsFromParticipation.InvitationExpired : ResultsFromParticipation.Declined;
    }

    //A student joins from Join a room, or rejoins after checking out (spec 05, D03). Free seats go first come, first served.
    //The transaction starts before anything is read, so two requests cannot both take the last seat.
    public async Task<ResultsFromParticipation> TryJoinBooking(int bookingId, int studentId, DateTime nowUtc)
    {
        await using var transaction = await _participantDb.StartTransaction();

        var booking = await _bookingDb.FindBookingById(bookingId); //Includes the room, for its capacity.
        if (booking == null || booking.Type != BookingType.StudentBooking) return ResultsFromParticipation.BookingNotFound;

        //The student's own row is checked before visibility, so members and former members of a Private booking do not get a 404.
        var own = await _participantDb.FindParticipation(bookingId, studentId);
        if (own == null && booking.Visibility != BookingVisibility.Public)
            return ResultsFromParticipation.BookingNotFound;

        if (await _attendance.ProcessDueReleaseInTransaction(bookingId, nowUtc))
        {
            await transaction.CommitAsync();
            return ResultsFromParticipation.BookingClosed;
        }

        if (own?.Status == ParticipantStatus.Joined) return ResultsFromParticipation.AlreadyMember; //A repeated Join changes nothing, JoinedUtc included.
        if (own != null && ParticipationRules.IsExpiredInvitation(own, booking, nowUtc))
        {
            //Removed so the one-row-per-student index allows the new membership. If the join fails below, the removal
            //is rolled back with the transaction, which does no harm: an expired invitation is ignored everywhere.
            await _participantDb.RemoveParticipation(own);
            own = null;
        }
        if (own?.Status == ParticipantStatus.Invited) return ResultsFromParticipation.AlreadyInvited; //They accept the invitation instead.

        //Left: no row, or a CheckedOut row. A former member needs no new invitation, even on a Private booking.
        if (own == null && booking.Visibility != BookingVisibility.Public) return ResultsFromParticipation.BookingNotFound;
        if (!ParticipationRules.IsOpen(booking, nowUtc)) return ResultsFromParticipation.BookingClosed;

        if (await _participantDb.HasJoinedOverlappingBooking(studentId, bookingId, booking.StartUtc, booking.EndUtc, nowUtc))
            return ResultsFromParticipation.Conflict;

        var participants = await _participantDb.GetParticipantsForBooking(bookingId);
        var seatsTaken = participants.Count(p => ParticipationRules.HoldsSeat(p, booking, nowUtc)); //The organiser's row counts once, like every other member.
        if (seatsTaken >= booking.Room.Capacity) return ResultsFromParticipation.Full;

        if (own != null)
        {
            await _participantDb.MarkJoined(own, nowUtc); //Back to Joined with a new JoinedUtc, so last in the handover order. No attendance record until they check in.
            await transaction.CommitAsync();
            return ResultsFromParticipation.Rejoined;
        }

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
}
