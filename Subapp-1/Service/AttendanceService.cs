using RoomBooking.DAL;
using RoomBooking.Models;

namespace RoomBooking.Service;

public class AttendanceService : IAttendanceService
{
    private readonly IBookingRepository _bookingDb;
    private readonly IParticipantRepository _participantDb;
    private readonly IAttendanceRepository _attendanceDb;

    public AttendanceService(IBookingRepository bookingDb, IParticipantRepository participantDb,
        IAttendanceRepository attendanceDb)
    {
        _bookingDb = bookingDb;
        _participantDb = participantDb;
        _attendanceDb = attendanceDb;
    }

    public async Task<AttendanceCheckResult> TryCheckIn(int bookingId, int studentId, DateTime nowUtc)
    {
        await using var transaction = await _participantDb.StartTransaction();
        var booking = await _bookingDb.FindBookingById(bookingId);
        if (booking == null || booking.Type != BookingType.StudentBooking)
            return AttendanceCheckResult.BookingNotFound;

        var participation = await _participantDb.FindParticipation(bookingId, studentId);
        if (participation == null || participation.Status != ParticipantStatus.Joined)
            return AttendanceCheckResult.NotMember;

        if (await ProcessDueReleaseInTransaction(bookingId, nowUtc))
        {
            await transaction.CommitAsync();
            return AttendanceCheckResult.BookingClosed;
        }

        if (!ParticipationRules.IsOpen(booking, nowUtc))
            return AttendanceCheckResult.BookingClosed;

        if (nowUtc < booking.StartUtc.AddMinutes(-15))
            return AttendanceCheckResult.TooEarly;

        if (await _attendanceDb.FindOpenAttendance(participation.BookingParticipantId) != null)
            return AttendanceCheckResult.AlreadyCheckedIn;

        if (await _attendanceDb.IsRoomOccupied(booking.RoomId, nowUtc, bookingId))
            return AttendanceCheckResult.RoomOccupied;

        await _attendanceDb.StartAttendance(participation.BookingParticipantId, nowUtc);
        if (await ProcessDueReleaseInTransaction(bookingId, nowUtc))
        {
            await transaction.CommitAsync();
            return AttendanceCheckResult.BookingClosed;
        }

        await transaction.CommitAsync();
        return AttendanceCheckResult.Success;
    }

    public async Task<AttendanceCheckResult> TryCheckOut(int bookingId, int studentId, DateTime nowUtc)
    {
        await using var transaction = await _participantDb.StartTransaction();
        var booking = await _bookingDb.FindBookingById(bookingId);
        if (booking == null || booking.Type != BookingType.StudentBooking)
            return AttendanceCheckResult.BookingNotFound;

        var participation = await _participantDb.FindParticipation(bookingId, studentId);
        if (participation == null || participation.Status != ParticipantStatus.Joined)
            return AttendanceCheckResult.NotMember;

        if (await ProcessDueReleaseInTransaction(bookingId, nowUtc))
        {
            await transaction.CommitAsync();
            return AttendanceCheckResult.BookingClosed;
        }

        var openAttendance = await _attendanceDb.FindOpenAttendance(participation.BookingParticipantId);
        if (openAttendance == null)
            return AttendanceCheckResult.NoOpenAttendance;

        if (!await _attendanceDb.CheckOutMember(participation, openAttendance.BookingAttendanceId, nowUtc))
            return AttendanceCheckResult.NoOpenAttendance;

        var remainingPresent = (await _attendanceDb.GetAttendanceForBooking(bookingId))
            .Count(a => a.CheckedOutUtc == null);

        if (remainingPresent < 2)
            await EndBookingInternal(booking, nowUtc);

        if (booking.OrganiserStudentId == studentId)
        {
            var checkedIn = (await _attendanceDb.GetAttendanceForBooking(bookingId))
                .Where(a => a.CheckedOutUtc == null)
                .Select(a => a.BookingParticipantId)
                .ToHashSet();

            var nextLeader = (await _participantDb.GetParticipantsForBooking(bookingId))
                .Where(p => p.StudentId != null && p.Status == ParticipantStatus.Joined && checkedIn.Contains(p.BookingParticipantId))
                .OrderBy(p => p.JoinedUtc ?? DateTime.MaxValue)
                .ThenBy(p => p.BookingParticipantId)
                .FirstOrDefault();

            if (nextLeader != null && nextLeader.StudentId != null)
                await _bookingDb.ChangeOrganiser(bookingId, nextLeader.StudentId.Value);
        }

        await transaction.CommitAsync();
        return AttendanceCheckResult.Success;
    }

    public async Task<AttendanceEndResult> TryEndBooking(int bookingId, int studentId, DateTime nowUtc)
    {
        await using var transaction = await _participantDb.StartTransaction();
        var booking = await _bookingDb.FindBookingById(bookingId);
        if (booking == null || booking.Type != BookingType.StudentBooking)
            return AttendanceEndResult.BookingNotFound;

        if (booking.OrganiserStudentId != studentId)
            return AttendanceEndResult.AccessDenied;

        if (await ProcessDueReleaseInTransaction(bookingId, nowUtc))
        {
            await transaction.CommitAsync();
            return AttendanceEndResult.AlreadyEnded;
        }

        if (!ParticipationRules.IsOpen(booking, nowUtc))
            return AttendanceEndResult.BookingClosed;

        await EndBookingInternal(booking, nowUtc);
        await transaction.CommitAsync();
        return AttendanceEndResult.Ended;
    }

    public async Task<int> ProcessDueRelease(DateTime nowUtc)
    {
        var ended = 0;
        var bookings = (await _bookingDb.GetAll())
            .Where(b => b.Type == BookingType.StudentBooking && b.AttendanceRulesApply &&
                        b.EarlyEndedUtc == null &&
                        (nowUtc >= b.EndUtc || nowUtc >= b.StartUtc.AddMinutes(15)))
            .Select(b => b.BookingId)
            .ToList();

        foreach (var bookingId in bookings)
        {
            await using var transaction = await _participantDb.StartTransaction();
            if (!await ProcessDueReleaseInTransaction(bookingId, nowUtc))
                continue;
            await transaction.CommitAsync();
            ended++;
        }

        return ended;
    }

    public async Task<bool> ProcessDueReleaseInTransaction(int bookingId, DateTime nowUtc)
    {
        var booking = await _bookingDb.FindBookingById(bookingId);
        if (booking == null || booking.Type != BookingType.StudentBooking)
            return false;
        if (booking.EarlyEndedUtc != null)
            return true;
        if (!booking.AttendanceRulesApply)
            return !ParticipationRules.IsOpen(booking, nowUtc);

        var dueDeadline = booking.StartUtc.AddMinutes(15);
        if (nowUtc >= ParticipationRules.EffectiveEndUtc(booking))
        {
            await EndBookingInternal(booking, ParticipationRules.EffectiveEndUtc(booking));
            return true;
        }

        if (nowUtc <= dueDeadline)
            return false;

        var attendances = (await _attendanceDb.GetAttendanceForBooking(bookingId)).ToList();
        if (TwoDifferentStudentsPresentTogether(attendances, booking.StartUtc, dueDeadline))
            return false;

        await EndBookingInternal(booking, dueDeadline);
        return true;
    }

    private static bool TwoDifferentStudentsPresentTogether(
        IReadOnlyList<BookingAttendance> attendances, DateTime startUtc, DateTime deadlineUtc)
    {
        var deadlineExclusive = deadlineUtc.AddTicks(1);
        var present = attendances
            .Where(a => a.BookingParticipant.StudentId != null)
            .Select(a => new
            {
                StudentId = a.BookingParticipant.StudentId!.Value,
                StartUtc = a.CheckedInUtc > startUtc ? a.CheckedInUtc : startUtc,
                EndUtc = a.CheckedOutUtc is DateTime checkedOut && checkedOut < deadlineExclusive
                    ? checkedOut
                    : deadlineExclusive
            })
            .Where(a => a.StartUtc < a.EndUtc)
            .ToList();

        for (var i = 0; i < present.Count; i++)
        for (var j = i + 1; j < present.Count; j++)
        {
            if (present[i].StudentId != present[j].StudentId &&
                present[i].StartUtc < present[j].EndUtc &&
                present[j].StartUtc < present[i].EndUtc)
                return true;
        }

        return false;
    }

    private async Task EndBookingInternal(Booking booking, DateTime endedUtc)
    {
        if (booking.EarlyEndedUtc != null)
            return;

        if (!await _bookingDb.SetEarlyEndedUtc(booking.BookingId, endedUtc))
            throw new InvalidOperationException($"Booking {booking.BookingId} disappeared while ending.");
        booking.EarlyEndedUtc = endedUtc;

        var openAttendances = (await _attendanceDb.GetAttendanceForBooking(booking.BookingId))
            .Where(a => a.CheckedOutUtc == null)
            .ToList();

        if (openAttendances.Count > 0)
            await _attendanceDb.CloseOpenAttendanceForBooking(booking.BookingId, endedUtc);

        var pendingInvites = (await _participantDb.GetParticipantsForBooking(booking.BookingId))
            .Where(p => p.Status == ParticipantStatus.Invited)
            .ToList();

        if (pendingInvites.Count > 0)
            await _participantDb.RemoveParticipationsById(pendingInvites.Select(p => p.BookingParticipantId));
    }
}
