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

        //The room must be free and empty: nobody checked in for another booking, and no other booking or campus block still using it.
        //Campus blocks have no attendance records, so the second check is the only one that sees them during early check-in.
        if (await _attendanceDb.IsRoomOccupied(booking.RoomId, nowUtc, bookingId) ||
            await _bookingDb.IsRoomInUseByAnotherBooking(booking.RoomId, bookingId, nowUtc))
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

    //bookingAttendanceId is the check-in the page showed. If the student has since checked out and in again,
    //an old page names a closed record, so nothing changes and an old request cannot close the newer check-in.
    public async Task<AttendanceCheckResult> TryCheckOut(int bookingId, int studentId, int bookingAttendanceId, DateTime nowUtc)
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

        if (!await _attendanceDb.CheckOutMember(participation, bookingAttendanceId, nowUtc))
            return AttendanceCheckResult.NoOpenAttendance;

        var remainingPresent = (await _attendanceDb.GetAttendanceForBooking(bookingId))
            .Count(a => a.CheckedOutUtc == null);

        if (remainingPresent < 2)
            await EndBookingInternal(booking, nowUtc, recordEarlyEnding: true);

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

        //End booking is for a session that has started. Before the start, the page offers Cancel instead (spec 04).
        if (nowUtc < booking.StartUtc)
            return AttendanceEndResult.NotStarted;

        await EndBookingInternal(booking, nowUtc, recordEarlyEnding: true);
        await transaction.CommitAsync();
        return AttendanceEndResult.Ended;
    }

    //Runs every 30 seconds and before pages that show availability or membership. The repository only returns bookings
    //that may still need a change, so finished bookings are not read again on every run.
    public async Task<int> ProcessDueRelease(DateTime nowUtc)
    {
        var ended = 0;
        var bookings = await _bookingDb.GetBookingIdsDueForRelease(nowUtc);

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

    /* True when the booking has ended, saving any due change first. Two kinds of ending:
       - A missed attendance deadline releases the booking at the deadline, even when this runs later, and records it in EarlyEndedUtc.
       - Reaching the scheduled end closes what is still open at EndUtc. EarlyEndedUtc stays null, because the booking did not end early.
       The deadline is checked first, so a booking processed after its scheduled end still records a missed deadline.
       Bookings without attendance rules (historical and sample bookings) are never changed here. */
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
        if (nowUtc > dueDeadline)
        {
            var attendances = (await _attendanceDb.GetAttendanceForBooking(bookingId)).ToList();
            if (!TwoDifferentStudentsPresentTogether(attendances, booking.StartUtc, dueDeadline))
            {
                await EndBookingInternal(booking, dueDeadline, recordEarlyEnding: true);
                return true;
            }
        }

        if (nowUtc < booking.EndUtc)
            return false;

        await EndBookingInternal(booking, booking.EndUtc, recordEarlyEnding: false);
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

    //Closes open attendance records at endedUtc and removes pending invitations. Memberships stay Joined as history.
    //recordEarlyEnding is true for a manual ending, a check-out that leaves fewer than two attendees and a missed deadline.
    private async Task EndBookingInternal(Booking booking, DateTime endedUtc, bool recordEarlyEnding)
    {
        if (booking.EarlyEndedUtc != null)
            return;

        if (recordEarlyEnding)
        {
            if (!await _bookingDb.SetEarlyEndedUtc(booking.BookingId, endedUtc))
                throw new InvalidOperationException($"Booking {booking.BookingId} disappeared while ending.");
            booking.EarlyEndedUtc = endedUtc;
        }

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
