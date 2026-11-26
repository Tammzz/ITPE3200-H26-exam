using RoomBooking.DTOs;
using RoomBooking.Models;
using RoomBooking.Service;

namespace RoomBooking.Helpers;

/* The attendance card on the booking page's Overview, with Subapp 1's rules (its AttendanceDisplay). Subapp 1 writes the
   card's texts there. The API gives the state and the times, and the client writes the same texts from them. The card
   only describes the booking now: AttendanceService decides again when the student checks in, checks out or ends it. */
public static class AttendanceCards
{
    // Two members must be checked in together by this many minutes after the start; check-in opens as long before it.
    private const int AttendanceWindowMinutes = 15;

    /* The card for the signed-in student, or null when they have no membership to show. records are the booking's
       attendance records with their participants and students. The due-release check must have run first, so a missed
       deadline is already saved. */
    public static AttendanceCard? For(Booking booking, int studentId, BookingParticipant? own,
        IReadOnlyList<BookingAttendance> records, DateTime nowUtc)
    {
        var deadlineUtc = booking.StartUtc.AddMinutes(AttendanceWindowMinutes);
        var isOpen = ParticipationRules.IsOpen(booking, nowUtc);
        var card = new AttendanceCard
        {
            State = AttendanceState.Upcoming,
            // At most one open record per member. Once the booking has ended nobody counts, as in AttendanceRepository:
            // a sample booking has no attendance rules, so a check-in still open at its end is never closed.
            CheckedInCount = isOpen ? records.Count(r => r.CheckedOutUtc == null) : 0,
            MembersNeeded = null,
            DeadlineUtc = booking.AttendanceRulesApply ? deadlineUtc : null, // The sample bookings have no attendance rules
            CheckInOpensUtc = booking.StartUtc.AddMinutes(-AttendanceWindowMinutes),
            OpenAttendanceId = null,
            CheckedOutUtc = null,
            CheckedOutAutomatically = false,
            CheckOut = null
        };

        // Ended or released: nobody can check in, out or rejoin any more.
        if (!isOpen)
        {
            if (BookingStatusRules.WasReleased(booking))
            {
                card.State = AttendanceState.Released;
                // Only on the student's own card, and only if the release closed their record.
                card.CheckedOutAutomatically = records.Any(r => r.BookingParticipant.StudentId == studentId
                    && r.CheckedOutAutomatically == true && r.CheckedOutUtc == booking.EarlyEndedUtc);
            }
            else
                card.State = booking.EarlyEndedUtc != null ? AttendanceState.EndedEarly : AttendanceState.Ended;
            return card;
        }

        if (own?.Status == ParticipantStatus.CheckedOut)
        {
            card.State = AttendanceState.CheckedOut;
            card.CheckedOutUtc = records.Where(r => r.BookingParticipantId == own.BookingParticipantId && r.CheckedOutUtc != null)
                .Max(r => r.CheckedOutUtc);
            return card;
        }
        if (own?.Status != ParticipantStatus.Joined)
            return null;

        // How many more must check in to keep the room. Only until the deadline passes: a booking still open after it was kept.
        if (booking.AttendanceRulesApply && nowUtc < deadlineUtc && card.CheckedInCount < 2)
            card.MembersNeeded = 2 - card.CheckedInCount;

        var ownOpen = records.FirstOrDefault(r => r.BookingParticipantId == own.BookingParticipantId && r.CheckedOutUtc == null);
        if (ownOpen != null)
        {
            card.State = AttendanceState.CheckedIn;
            card.OpenAttendanceId = ownOpen.BookingAttendanceId;
            card.CheckOut = CheckOut(booking, studentId, records);
        }
        else if (nowUtc < card.CheckInOpensUtc)
            card.State = AttendanceState.Upcoming;
        else
            // Check-in is open before the start, and until the deadline on a booking with attendance rules. After that,
            // after rejoining, or on a sample booking, the student just isn't checked in.
            card.State = nowUtc < booking.StartUtc || (booking.AttendanceRulesApply && nowUtc < deadlineUtc)
                ? AttendanceState.CheckInOpen
                : AttendanceState.NotCheckedIn;
        return card;
    }

    /* The check-out dialog, as the service would decide it now. With fewer than 2 other members checked in, checking out
       ends the booking for everyone. Otherwise the organiser hands the booking over to the member still checked in who
       joined first, and anyone else just leaves and can rejoin. */
    private static CheckOutPreview CheckOut(Booking booking, int studentId, IReadOnlyList<BookingAttendance> records)
    {
        var othersPresent = records.Where(r => r.CheckedOutUtc == null && r.BookingParticipant.StudentId != studentId).ToList();
        if (othersPresent.Count < 2)
            return new CheckOutPreview { EndsBooking = true, NextOrganiserName = null };
        if (booking.OrganiserStudentId != studentId)
            return new CheckOutPreview { EndsBooking = false, NextOrganiserName = null };

        // The same order as the service's handover: earliest join time, unknown join times last, then the lowest id.
        var next = othersPresent.Select(r => r.BookingParticipant)
            .Where(p => p.Status == ParticipantStatus.Joined && p.Student != null)
            .OrderBy(p => p.JoinedUtc ?? DateTime.MaxValue)
            .ThenBy(p => p.BookingParticipantId)
            .FirstOrDefault();
        return new CheckOutPreview { EndsBooking = false, NextOrganiserName = next?.Student!.Name };
    }
}
