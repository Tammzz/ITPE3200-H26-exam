using RoomBooking.DAL;
using RoomBooking.Models;

namespace RoomBooking.Service;

// Implements the attendance rules for checking in and out of a booking. The controller calls this service, which calls the repositories to read and write the database.
public class AttendanceService : IAttendanceService
{
    private readonly IBookingRepository _bookings;
    private readonly IParticipantRepository _participants;
    private readonly IAttendanceRepository _attendance;

    private readonly IEndingService _ending;

    public AttendanceService(
        IBookingRepository bookings,
        IParticipantRepository participants,
        IAttendanceRepository attendance,
        IEndingService ending)
    {
        _bookings = bookings;
        _participants = participants;
        _attendance = attendance;
        _ending = ending;
    }

    // The controller calls this when a student presses the check-in button. 
    // The service checks the rules and returns a result that the controller turns into a page or message.
    public async Task<AttendanceResult> TryCheckIn(
        int bookingId, int studentId, DateTime nowUtc)
    {
        await using var transaction = await _participants.StartTransaction(); // Awaits the transaction so that the service can roll back if any rule fails.
        await _ending.ProcessDueReleasesInTransaction(nowUtc);
        var booking = await _bookings.FindBookingById(bookingId); // Checks the booking exists and reads its start and end times, and the room ID. The service uses this to check the rules.
        if (booking == null) return AttendanceResult.BookingNotFound;

        if (!await _ending.EnsureActiveInTransaction(bookingId, nowUtc))
        {
            await transaction.CommitAsync();
            return AttendanceResult.BookingEnded;
        }

        // Checking whether the student is a member of the booking.
        var participant =
            await _participants.FindParticipation(bookingId, studentId);

        // Rule: The student is not a member of the booking, so they cannot check in.
        if (participant?.Status != ParticipantStatus.Joined)
            return AttendanceResult.NotMember;

        // Rule: The student is already checked in, so they cannot check in again.
        if (await _attendance.FindOpenAttendance(
                participant.BookingParticipantId) is not null)
            return AttendanceResult.AlreadyCheckedIn;

        // Logic for Early Check-in
        // Rule: The student is trying to check in too early, so they cannot check in yet.
        if (nowUtc < booking.StartUtc.AddMinutes(-15))
            return AttendanceResult.TooEarly;

        // Rule: The room is occupied by another booking, so the student cannot check in.
        if (nowUtc < booking.StartUtc &&
            await _attendance.IsRoomOccupied(booking.RoomId, nowUtc, bookingId))
            return AttendanceResult.RoomOccupied;

        await _attendance.StartAttendance(
            participant.BookingParticipantId, nowUtc);

        await transaction.CommitAsync();
        return AttendanceResult.CheckedIn;
    }

    // The controller calls this when a student presses the check-out button. 
    // The service checks the rules and returns a result that the controller turns into a page or message.
    public async Task<AttendanceResult> TryCheckOut(
    int bookingId, int studentId, int bookingAttendanceId, DateTime nowUtc)
    {
        await using var transaction = await _participants.StartTransaction(); // Awaits the transaction so that the service can roll back if any rule fails.
        await _ending.ProcessDueReleasesInTransaction(nowUtc);

        // Checks the booking exists and reads its start and end times, and the room ID. The service uses this to check the rules.
        var booking = await _bookings.FindBookingById(bookingId);
        if (booking == null) return AttendanceResult.BookingNotFound;

        if (!await _ending.EnsureActiveInTransaction(bookingId, nowUtc))
        {
            await transaction.CommitAsync();
            return AttendanceResult.BookingEnded;
        }

        var participant = await _participants.FindParticipation(bookingId, studentId); // Checks if the student is a member of the booking.

        // Rule: The student is not a member of the booking, so they cannot check out.
        if (participant?.Status != ParticipantStatus.Joined)
            return AttendanceResult.NotMember;

        // Checks if the student has an open attendance record
        var checkedOut = await _attendance.CheckOutMember(
            participant, bookingAttendanceId, nowUtc);

        // Rule: The student does not have an open attendance record, so they cannot check out.
        if (!checkedOut)
            return AttendanceResult.StaleAttendance;

        // Checks if there are enough participants remaining to keep the booking active.
        var visits = await _attendance.GetAttendanceForBooking(bookingId);
        var remaining = visits
            .Where(a => a.CheckedOutUtc == null &&
                        a.BookingParticipant.Status == ParticipantStatus.Joined &&
                        a.BookingParticipant.StudentId != null)
            .Select(a => a.BookingParticipant.StudentId)
            .Distinct()
            .Count();

        // Rule: The booking must have min. 2 participants to remain active. If the remaining participants are less than 2, the booking is ended.
        if (remaining < 2)
        {
            await _ending.EndForInsufficientAttendanceInTransaction(bookingId, nowUtc);
            await transaction.CommitAsync();
            return AttendanceResult.CheckedOutAndEnded;
        }

        // If the student is the organiser and they are checking out, the organiser role is transferred to another participant.
        if (booking.OrganiserStudentId == studentId)
        {
            var checkedInIds = visits
                .Where(a => a.CheckedOutUtc == null &&
                            a.BookingParticipant.Status == ParticipantStatus.Joined &&
                            a.BookingParticipant.StudentId != null)
                .Select(a => a.BookingParticipantId)
                .ToHashSet();

            var successor = (await _participants.GetParticipantsForBooking(bookingId))
                .FirstOrDefault(p => p.Status == ParticipantStatus.Joined &&
                            p.StudentId != null &&
                            checkedInIds.Contains(p.BookingParticipantId));

            if (successor?.StudentId is not int successorStudentId)
                throw new InvalidOperationException(
                    $"Booking {bookingId} has no checked-in member after its organiser checked out.");

            if (!await _bookings.ChangeOrganiser(bookingId, successorStudentId))
                throw new InvalidOperationException(
                    $"Booking {bookingId} disappeared during organiser handover.");
        }

        await transaction.CommitAsync();
        return AttendanceResult.CheckedOut;
    }
}