namespace RoomBooking.Service;

using RoomBooking.DAL;
using RoomBooking.Models;
using RoomBooking.Helpers;


public class BookingService : IBookingService
{
    private readonly IBookingRepository _bookingDb;
    private readonly IRoomRepository _roomDb;
    private readonly IParticipantRepository _participantDb;
    private readonly IAttendanceRepository _attendanceDb;
    private readonly IStudentRepository _studentDb;
    private readonly IAttendanceService _attendance;

    public BookingService(IBookingRepository bookingDb, IRoomRepository roomDb, IParticipantRepository participantDb, IAttendanceRepository attendanceDb,
        IStudentRepository studentDb, IAttendanceService attendance)
    {
        _bookingDb = bookingDb;
        _roomDb = roomDb;
        _participantDb = participantDb;
        _attendanceDb = attendanceDb;
        _studentDb = studentDb;
        _attendance = attendance;
    }

    //Bookings start and end on the hour or half hour, so the shortest booking is 30 minutes.
    //Oslo is a whole number of hours from UTC, so checking the UTC minutes is the same as checking campus time.
    private static bool IsValidTimeRange(DateTime startUtc, DateTime endUtc)
    {
        static bool OnHalfHour(DateTime t) => t.Minute % 30 == 0 && t.Second == 0 && t.Millisecond == 0;
        return endUtc > startUtc && OnHalfHour(startUtc) && OnHalfHour(endUtc);
    }

    //Private or Public, and a programme/course pair from D04 (spec 05). The form should stop a bad value first; this is the service-side guard.
    private static bool IsValidActivity(Booking booking) =>
        Enum.IsDefined(booking.Visibility) && ActivityOptions.IsValid(booking.ActivityProgramme, booking.CourseCode);
        //The Enum.IsDefined captures if one enters a visibility that is nor private or public, as only 0 which is private and 1 Public exist in our visibility class. 

    public async Task<ResultsFromBooking> TryCreateBooking(Booking booking, DateTime nowUtc, IReadOnlyList<string>? inviteeEmails = null)
    {

        if (!IsValidTimeRange(booking.StartUtc, booking.EndUtc)) return ResultsFromBooking.InvalidTimeRange; ////The overlap check below only works for a valid range.
        if (!IsValidActivity(booking)) return ResultsFromBooking.InvalidActivity;

        await _attendance.ProcessDueRelease(nowUtc);
        await using var transaction = await _bookingDb.StartTransaction(); //used to start and can use the var later to commit transaction. Transaction is for avoiding raceconflict situations when booking
        var room = await _roomDb.GetRoomWithBookings(booking.RoomId, booking.StartUtc, booking.EndUtc);
        if (room == null) return ResultsFromBooking.NotFoundRoom;
        bool checkBookingOverlap = room.Bookings.Any(b =>
             b.StartUtc < booking.EndUtc && (b.EarlyEndedUtc ?? b.EndUtc) > booking.StartUtc
            );
        if (checkBookingOverlap) return ResultsFromBooking.Clash;

        //Someone may already be in the room after an early check-in for the next booking (D18). Bookings are on :00 or :30 and cannot
        //overlap that next booking, so only a new booking that covers right now can meet them.
        if (booking.StartUtc <= nowUtc && nowUtc < booking.EndUtc && await _attendanceDb.IsRoomOccupied(booking.RoomId, nowUtc))
            return ResultsFromBooking.Clash;

        //D20: the organiser may not already be an active member of another booking at this time, as when joining (D03).
        //Inside the transaction, so two creations by the same organiser at the same moment cannot both pass.
        if (booking.OrganiserStudentId is int organiserToCheck
            && await IsOrganiserBusy(organiserToCheck, booking.StartUtc, booking.EndUtc, nowUtc))
            return ResultsFromBooking.OrganiserBusy;

        //Initial invitations (spec 04): every email must be usable and everyone must fit, or nothing is saved.
        var invitees = new List<Student>();
        if (inviteeEmails is { Count: > 0 })
        {
            if (booking.OrganiserStudentId is not int inviterId) return ResultsFromBooking.InvalidInvitees; //Only an organiser invites.
            var (found, problems) = await FindInvitees(inviterId, inviteeEmails);
            if (problems.Count > 0) return ResultsFromBooking.InvalidInvitees;
            if (1 + found.Count > room.Capacity) return ResultsFromBooking.TooManyInvitees; //The organiser takes one seat.
            invitees = found;
        }

        await _bookingDb.Create(booking);
        //The organiser is a member too, so they take one seat, can check in and appear in the member list (spec 05).
        //Saved in the same transaction as the booking: if this fails, the booking is not saved either.
        if (booking.OrganiserStudentId is int organiserId)
        {
            await _participantDb.AddParticipation(new BookingParticipant
            {
                BookingId = booking.BookingId, // BookingId of the booking, linking to the Booking entity.
                StudentId = organiserId, // StudentId of the organiser, linking to the Student entity.
                Status = ParticipantStatus.Joined, // The organiser is automatically considered to have joined the booking.
                JoinedUtc = nowUtc // The time the organiser joined the booking: the server time passed in by the controller.
            });
        }
        //One pending invitation per invitee, in the same transaction. Each holds a seat until it expires (spec 05).
        foreach (var invitee in invitees)
        {
            await _participantDb.AddParticipation(new BookingParticipant
            {
                BookingId = booking.BookingId, StudentId = invitee.StudentId, Status = ParticipantStatus.Invited, InvitedUtc = nowUtc
            });
        }
        await transaction.CommitAsync(); // the staged data is actually applied to the db
        return ResultsFromBooking.Success;
    }

    //For the form's review step: which invitee emails are not usable, by their position in the list.
    public async Task<IReadOnlyDictionary<int, InviteeProblem>> CheckInvitees(int organiserStudentId, IReadOnlyList<string> inviteeEmails) =>
        (await FindInvitees(organiserStudentId, inviteeEmails)).Problems;

    /* D20: is the organiser already a joined member of another booking at this time? Used by TryCreateBooking, and by
       the booking form before Confirm. Same overlap rule as joining (D03): joined memberships only, each booking's actual
       end, and bookings that have ended are ignored. The query skips the booking whose ID it is given, for edits. A new
       booking has no ID yet, so 0 skips nothing. It only reads. */
    public Task<bool> IsOrganiserBusy(int organiserStudentId, DateTime startUtc, DateTime endUtc, DateTime nowUtc) =>
        _participantDb.HasJoinedOverlappingBooking(organiserStudentId, 0, startUtc, endUtc, nowUtc);

    //Looks up each email with Identity's normaliser (StudentRepository.FindStudentByEmail). The same student twice counts as repeated.
    private async Task<(List<Student> Found, Dictionary<int, InviteeProblem> Problems)> FindInvitees(int organiserStudentId, IReadOnlyList<string> emails)
    {
        var found = new List<Student>();
        var problems = new Dictionary<int, InviteeProblem>();
        for (var i = 0; i < emails.Count; i++)
        {
            var student = await _studentDb.FindStudentByEmail(emails[i]);
            if (student == null) problems[i] = InviteeProblem.NotRegistered;
            else if (student.StudentId == organiserStudentId) problems[i] = InviteeProblem.Organiser;
            else if (found.Any(s => s.StudentId == student.StudentId)) problems[i] = InviteeProblem.Repeated;
            else found.Add(student);
        }
        return (found, problems);
    }
    
    //Saves an edit (spec 04). Changing the room, date or time also follows D08 (Edits after others join); text-only edits skip those checks.
    //Everything runs in one transaction, so a join or an invitation at the same moment cannot overfill a smaller room.
    public async Task<ResultsFromBooking> TryUpdateBooking(Booking booking, DateTime nowUtc)
    {
        if (!IsValidTimeRange(booking.StartUtc, booking.EndUtc)) return ResultsFromBooking.InvalidTimeRange;
        if (!IsValidActivity(booking)) return ResultsFromBooking.InvalidActivity;

        await _attendance.ProcessDueRelease(nowUtc);
        await using var transaction = await _bookingDb.StartTransaction(); //used to start and can use the var later to commit transaction. Transaction is for avoiding raceconflict situations when booking
        var stored = await _bookingDb.FindBookingById(booking.BookingId);
        if (stored == null) return ResultsFromBooking.BookingNotFound;

        var changesRoomOrTime = booking.RoomId != stored.RoomId || booking.StartUtc != stored.StartUtc || booking.EndUtc != stored.EndUtc;
        if (changesRoomOrTime && await IsRoomOrTimeLocked(stored, booking, nowUtc)) return ResultsFromBooking.RoomOrTimeChangeRefused;

        var room = await _roomDb.GetRoomWithBookings(booking.RoomId, booking.StartUtc, booking.EndUtc);
        if (room == null) return ResultsFromBooking.NotFoundRoom;
        bool checkBookingOverlap = room.Bookings.Any(b => booking.BookingId != b.BookingId && // skips the booking being edited so we do not get clash for a say description change
            b.StartUtc < booking.EndUtc && (b.EarlyEndedUtc ?? b.EndUtc) > booking.StartUtc);
        if (checkBookingOverlap) return ResultsFromBooking.Clash;

        if (changesRoomOrTime && !await EveryoneFitsAndIsFree(stored, booking, room.Capacity, nowUtc)) return ResultsFromBooking.RoomOrTimeChangeRefused;

        await _bookingDb.Update(booking);
        await transaction.CommitAsync();
        return ResultsFromBooking.Success;
    }

    /* Cancel booking: only the current organiser, and only before the scheduled start.
       An early check-in does not block it. Neither does an ending before the start (a check-out after an early check-in),
       because a booking cancelled before it starts should not stay in anyone's history.
       The checks and the delete share one transaction, so the booking cannot start, change organiser or be cancelled twice in between.
       The database deletes the booking's messages, participants and their attendance records with it. Room and Student rows stay. */
    public async Task<ResultsFromCancellation> TryCancelBooking(int bookingId, int studentId, DateTime nowUtc)
    {
        await using var transaction = await _bookingDb.StartTransaction();
        var booking = await _bookingDb.FindBookingById(bookingId);
        if (booking == null || booking.Type != BookingType.StudentBooking) return ResultsFromCancellation.BookingNotFound;
        if (booking.OrganiserStudentId != studentId) return ResultsFromCancellation.AccessDenied;
        if (nowUtc >= booking.StartUtc) return ResultsFromCancellation.AlreadyStarted; //Also refuses a request from an old confirmation page.

        //No due-release check: a release only happens after the start, and cancellation stops at the start.
        if (!await _bookingDb.Delete(bookingId)) return ResultsFromCancellation.BookingNotFound;
        await transaction.CommitAsync();
        return ResultsFromCancellation.Cancelled;
    }

    //D08: the room, date and times are locked once the booking has started or anyone has checked in, and a new start must be in the future.
    //End booking is the only way to finish early.
    private async Task<bool> IsRoomOrTimeLocked(Booking stored, Booking changed, DateTime nowUtc) =>
        stored.StartUtc <= nowUtc
        || (await _attendanceDb.GetAttendanceForBooking(stored.BookingId)).Any()
        || changed.StartUtc <= nowUtc;

    //D08: the new room fits everyone holding a seat (joined members and unexpired invitations, the organiser's row once),
    //and the organiser and every joined member are free at the new time (D03's overlap rule). Pending invitees are not checked.
    //Invitation expiry follows the start, so seats are counted against the changed times.
    private async Task<bool> EveryoneFitsAndIsFree(Booking stored, Booking changed, int newCapacity, DateTime nowUtc)
    {
        var participants = (await _participantDb.GetParticipantsForBooking(stored.BookingId)).ToList();
        if (participants.Count(p => ParticipationRules.HoldsSeat(p, changed, nowUtc)) > newCapacity) return false;

        var members = participants.Where(p => p.Status == ParticipantStatus.Joined && p.StudentId != null)
            .Select(p => p.StudentId!.Value).ToHashSet();
        if (stored.OrganiserStudentId is int organiserId) members.Add(organiserId); //Normally already a Joined row; added in case an older booking has none.
        foreach (var studentId in members)
        {
            if (await _participantDb.HasJoinedOverlappingBooking(studentId, stored.BookingId, changed.StartUtc, changed.EndUtc, nowUtc)) return false;
        }
        return true;
    }
}
