using RoomBooking.DAL;
using RoomBooking.Models;

namespace RoomBooking.Service;

public class ParticipationService : IParticipationService
{
    private readonly IBookingRepository _bookingDb;
    private readonly IParticipantRepository _participantDb;
    private readonly IStudentRepository _studentDb;

    public ParticipationService(IBookingRepository bookingDb, IParticipantRepository participantDb, IStudentRepository studentDb)
    {
        _bookingDb = bookingDb;
        _participantDb = participantDb;
        _studentDb = studentDb;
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
            //Every booking counts as private until the visibility field exists (D15's default). A student with no link
            //to it must not learn it exists (404). A member or invitee can see it, but may not invite.
            var callerRow = await _participantDb.FindParticipation(bookingId, organiserStudentId);
            return callerRow == null ? ResultsFromParticipation.BookingNotFound : ResultsFromParticipation.AccessDenied;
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
        if (existing?.Status == ParticipantStatus.Joined) return ResultsFromParticipation.AlreadyMember;
        if (existing?.Status == ParticipantStatus.Invited) return ResultsFromParticipation.AlreadyInvited;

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
}
