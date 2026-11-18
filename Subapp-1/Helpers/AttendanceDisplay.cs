using System.Globalization;
using RoomBooking.Models;
using RoomBooking.Service;
using RoomBooking.ViewModels;

namespace RoomBooking.Helpers;

/* Texts for the attendance card and the Check out dialog on the booking Overview (Figma Attend / *).
   They only describe what the page shows now. The attendance service decides again when a form is posted,
   so an old page can never check anyone in or out, hand over or end a booking on its own. */
public static class AttendanceDisplay
{
    // Two members must be checked in together by this many minutes after the start; check-in opens as long before it.
    private const int AttendanceWindowMinutes = 15;

    // Where the card's actions go. CheckOut takes the attendance record the card shows.
    public record CardLinks(string CheckIn, Func<int, string> CheckOut, string Rejoin);

    /* The card for the signed-in student, or null when they have no membership to show (a deleted row or a
       pending invitation, which never reach the Overview). records are the booking's attendance records with
       their participants. The due-release check must have run first, so a missed deadline is already saved.
       handedOverTo is the new organiser's name right after this student checked out and handed over. */
    public static AttendanceCardModel? Card(Booking booking, int studentId, BookingParticipant? own,
        IReadOnlyList<BookingAttendance> records, DateTime nowUtc, CardLinks links, string? handedOverTo = null)
    {
        var end = Time(booking.EndUtc);
        var deadline = Time(booking.StartUtc.AddMinutes(AttendanceWindowMinutes));

        // Ended or released. The action is hidden: nobody can check in, out or rejoin any more.
        if (!ParticipationRules.IsOpen(booking, nowUtc))
        {
            if (BookingDisplay.WasReleased(booking))
            {
                // "Checked out automatically" only on the student's own card, and only if the release closed their record.
                var closedByRelease = records.Any(r => r.BookingParticipant.StudentId == studentId
                    && r.CheckedOutAutomatically == true && r.CheckedOutUtc == booking.EarlyEndedUtc);
                return new AttendanceCardModel("The room was released",
                    $"Fewer than 2 members checked in by {deadline}, so the booking ended."
                    + (closedByRelease ? " You were checked out automatically." : ""));
            }

            // A booking that ran to its scheduled end did not end early, so it gets its own sentence.
            return new AttendanceCardModel("This booking has ended", booking.EarlyEndedUtc != null
                ? "It ended early, so the room is free for others. Anyone still checked in was checked out."
                : $"It ended at {end}. Anyone still checked in was checked out.");
        }

        if (own?.Status == ParticipantStatus.CheckedOut)
        {
            var left = records.Where(r => r.BookingParticipantId == own.BookingParticipantId && r.CheckedOutUtc != null)
                .Max(r => r.CheckedOutUtc);
            return new AttendanceCardModel(left is DateTime leftUtc ? $"You checked out at {Time(leftUtc)}" : "You checked out",
                (handedOverTo != null ? $"{handedOverTo} is now the organiser. " : "") + "You can rejoin while the booking is active.")
            {
                Action = new AttendanceActionModel("Rejoin", links.Rejoin, IsPost: true, Primary: true, Id: "rejoin")
            };
        }

        if (own?.Status != ParticipantStatus.Joined) return null;

        // Who is here now: one open record per member at most (a unique index makes sure of it).
        var present = records.Count(r => r.CheckedOutUtc == null);
        var ownOpen = records.FirstOrDefault(r => r.BookingParticipantId == own.BookingParticipantId && r.CheckedOutUtc == null);

        /* Sample bookings have no attendance rules: they are never released, so their texts leave out the deadline.
           For the others, the deadline sentence only matters until it has passed (a booking still open after it was kept). */
        var deadlineApplies = booking.AttendanceRulesApply && nowUtc < booking.StartUtc.AddMinutes(AttendanceWindowMinutes);
        var checkInWhenHere = $"Check in when you’re in the room. The booking ends at {end}.";

        if (ownOpen != null)
        {
            var description = deadlineApplies && present < 2
                ? $"{MembersStillNeeded(present)} by {deadline} to keep the room."
                : $"{present} {(present == 1 ? "member is" : "members are")} checked in. The room is yours until {end}.";
            return new AttendanceCardModel("You’re checked in", description)
            {
                Action = new AttendanceActionModel("Check out", links.CheckOut(ownOpen.BookingAttendanceId), IsPost: false, Primary: false, Id: "check-out")
            };
        }

        // Before check-in opens the card only says what is coming.
        var opensUtc = CheckInOpensUtc(booking);
        if (nowUtc < opensUtc)
        {
            return new AttendanceCardModel("Your booking is upcoming", booking.AttendanceRulesApply
                ? $"2 members must check in by {deadline} to keep the room."
                : $"Check-in opens at {Time(opensUtc)}.");
        }

        var checkIn = new AttendanceActionModel("Check in", links.CheckIn, IsPost: true, Primary: true, Id: "check-in");
        if (deadlineApplies)
        {
            return new AttendanceCardModel("Check-in is open",
                present < 2 ? $"{MembersStillNeeded(present)} by {deadline} to keep the room." : checkInWhenHere) { Action = checkIn };
        }

        // After the deadline (the booking was kept), after rejoining, or on a sample booking.
        return new AttendanceCardModel(nowUtc < booking.StartUtc ? "Check-in is open" : "You’re not checked in", checkInWhenHere)
        {
            Action = checkIn
        };
    }

    // "2 members must check in" with nobody there yet, "1 more member must check in" with one.
    private static string MembersStillNeeded(int present) =>
        present == 0 ? "2 members must check in" : "1 more member must check in";

    // The "Check out?" dialog's texts, chosen from who is checked in now.
    public record CheckOutPreview(string Title, string Description, string ActionLabel, bool ShowsBooking);

    /* What checking out will do, as the service would decide it now:
       - fewer than 2 members stay checked in: the booking ends for everyone (Figma checkout-ends-confirm);
       - the organiser leaves: the member still checked in who joined first becomes the organiser (checkout-confirm);
       - anyone else just leaves and can rejoin. */
    public static CheckOutPreview CheckOut(Booking booking, int studentId, IReadOnlyList<BookingAttendance> records)
    {
        var othersPresent = records.Where(r => r.CheckedOutUtc == null && r.BookingParticipant.StudentId != studentId).ToList();
        if (othersPresent.Count < 2)
            return new CheckOutPreview("Check out and end the booking?",
                "Checking out leaves fewer than 2 members checked in, so it ends the booking for everyone and frees the room.",
                "Check out and end", ShowsBooking: false);

        const string rejoin = "You can rejoin while the booking is active.";
        if (booking.OrganiserStudentId != studentId)
            return new CheckOutPreview("Check out?", rejoin, "Check out", ShowsBooking: true);

        // The same order as the service's handover: earliest join time, unknown join times last, then the lowest id.
        var next = othersPresent.Select(r => r.BookingParticipant)
            .Where(p => p.Status == ParticipantStatus.Joined && p.Student != null)
            .OrderBy(p => p.JoinedUtc ?? DateTime.MaxValue)
            .ThenBy(p => p.BookingParticipantId)
            .FirstOrDefault();
        return new CheckOutPreview("Check out?",
            next == null ? rejoin : $"{next.Student!.Name} becomes the organiser. {rejoin}", "Check out", ShowsBooking: true);
    }

    // Check-in opens 15 minutes before the start, the same rule the attendance service applies.
    public static DateTime CheckInOpensUtc(Booking booking) => booking.StartUtc.AddMinutes(-AttendanceWindowMinutes);

    // A campus time of day: "14:15".
    public static string Time(DateTime utc) =>
        CampusTimeConversion.TryToConvertToCampusTime(utc).ToString("HH:mm", CultureInfo.InvariantCulture);
}
