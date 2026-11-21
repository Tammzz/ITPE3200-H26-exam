using RoomBooking.Service;

namespace RoomBooking.Helpers;

/* The status code for every service result, as listed under Results in specs/phase-03/api-contract.md.
   One place, so every endpoint answers a result the same way. The few results that mean something else on some
   endpoints (the contract says which) are handled by those endpoints before they ask here. */
public static class ResultStatus
{
    private const int Ok = 200, Created = 201, NoContent = 204, Invalid = 400, Forbidden = 403, NotFound = 404,
        Refused = 409, ServerError = 500;

    private static readonly Dictionary<Enum, int> Statuses = new()
    {
        [ResultsFromRegistration.Registered] = Created,
        [ResultsFromRegistration.InvalidFields] = Invalid,
        [ResultsFromRegistration.Failed] = ServerError,

        [ResultsFromSignIn.SignedIn] = Ok,
        [ResultsFromSignIn.Failed] = Invalid,
        [ResultsFromSignIn.LockedOut] = Refused,
        [ResultsFromSignIn.AccountUnavailable] = Forbidden,

        [ResultsFromPasswordChange.Changed] = NoContent,
        [ResultsFromPasswordChange.InvalidFields] = Invalid,
        [ResultsFromPasswordChange.WrongCurrentPassword] = Invalid,
        [ResultsFromPasswordChange.AccountNotFound] = NotFound,
        [ResultsFromPasswordChange.Failed] = ServerError,

        [ResultsFromProfileUpdate.Saved] = Ok,
        [ResultsFromProfileUpdate.InvalidProfile] = Invalid,
        [ResultsFromProfileUpdate.ProfileNotFound] = NotFound,

        [ResultsFromProfileDeletion.Deleted] = NoContent,
        [ResultsFromProfileDeletion.CheckedIn] = Refused,
        [ResultsFromProfileDeletion.OrganisesUnfinishedBooking] = Refused,
        [ResultsFromProfileDeletion.ProfileNotFound] = NotFound,

        [ResultsFromBooking.Success] = Ok, // Creating answers 201 itself.
        [ResultsFromBooking.Clash] = Refused,
        [ResultsFromBooking.NotFoundRoom] = NotFound,
        [ResultsFromBooking.BookingNotFound] = NotFound,
        [ResultsFromBooking.InvalidTimeRange] = Invalid,
        [ResultsFromBooking.InvalidActivity] = Invalid,
        [ResultsFromBooking.RoomOrTimeChangeRefused] = Refused,
        [ResultsFromBooking.InvalidInvitees] = Invalid,
        [ResultsFromBooking.TooManyInvitees] = Invalid,
        [ResultsFromBooking.OrganiserBusy] = Refused,

        [ResultsFromCancellation.Cancelled] = NoContent,
        [ResultsFromCancellation.BookingNotFound] = NotFound,
        [ResultsFromCancellation.AccessDenied] = Forbidden,
        [ResultsFromCancellation.AlreadyStarted] = Refused,

        [ResultsFromParticipation.Invited] = Created,
        [ResultsFromParticipation.Accepted] = Ok,
        [ResultsFromParticipation.Declined] = NoContent,
        [ResultsFromParticipation.Joined] = Ok,
        [ResultsFromParticipation.Rejoined] = Ok,
        [ResultsFromParticipation.AlreadyMember] = Refused, // Joining and accepting answer 200 themselves.
        [ResultsFromParticipation.AlreadyInvited] = Refused,
        [ResultsFromParticipation.Full] = Refused,
        [ResultsFromParticipation.Conflict] = Refused,
        [ResultsFromParticipation.StudentNotFound] = Invalid, // Inviting adds the field error on "email".
        [ResultsFromParticipation.InvitationNotFound] = NotFound,
        [ResultsFromParticipation.InvitationExpired] = Refused,
        [ResultsFromParticipation.BookingNotFound] = NotFound,
        [ResultsFromParticipation.BookingClosed] = Refused,
        [ResultsFromParticipation.AccessDenied] = Forbidden,

        [AttendanceCheckResult.Success] = Ok,
        [AttendanceCheckResult.BookingNotFound] = NotFound,
        [AttendanceCheckResult.NotMember] = Refused,
        [AttendanceCheckResult.AccessDenied] = Forbidden,
        [AttendanceCheckResult.BookingClosed] = Refused,
        [AttendanceCheckResult.TooEarly] = Refused,
        [AttendanceCheckResult.RoomOccupied] = Refused,
        [AttendanceCheckResult.AlreadyCheckedIn] = Ok,
        [AttendanceCheckResult.NoOpenAttendance] = Refused,

        [AttendanceEndResult.Ended] = NoContent,
        [AttendanceEndResult.AlreadyEnded] = Refused,
        [AttendanceEndResult.BookingNotFound] = NotFound,
        [AttendanceEndResult.AccessDenied] = Forbidden,
        [AttendanceEndResult.BookingClosed] = Refused,
        [AttendanceEndResult.NotStarted] = Refused,

        [ResultsFromMessage.Sent] = Created,
        [ResultsFromMessage.Edited] = Ok,
        [ResultsFromMessage.Deleted] = NoContent,
        [ResultsFromMessage.Blank] = Invalid,
        [ResultsFromMessage.TooLong] = Invalid,
        [ResultsFromMessage.BookingNotFound] = NotFound,
        [ResultsFromMessage.MessageNotFound] = NotFound,
        [ResultsFromMessage.AccessDenied] = Forbidden,
        [ResultsFromMessage.CheckedOut] = Refused,
        [ResultsFromMessage.BookingEnded] = Refused,
    };

    public static int For(Enum result) =>
        Statuses.TryGetValue(result, out var status)
            ? status
            : throw new InvalidOperationException($"No status code for {result.GetType().Name}.{result}. Add it here and to the API contract.");

    /* Runs at startup, so a result added to a service later without a status stops the API at once
       instead of failing on the first request that returns it. */
    public static void CheckEveryResultHasAStatus()
    {
        Type[] results = [typeof(ResultsFromRegistration), typeof(ResultsFromSignIn), typeof(ResultsFromPasswordChange),
            typeof(ResultsFromProfileUpdate), typeof(ResultsFromProfileDeletion), typeof(ResultsFromBooking),
            typeof(ResultsFromCancellation), typeof(ResultsFromParticipation), typeof(AttendanceCheckResult),
            typeof(AttendanceEndResult), typeof(ResultsFromMessage)];
        var missing = results.SelectMany(type => Enum.GetValues(type).Cast<Enum>())
            .Where(result => !Statuses.ContainsKey(result))
            .Select(result => $"{result.GetType().Name}.{result}")
            .ToList();
        if (missing.Count > 0)
            throw new InvalidOperationException("No status code for " + string.Join(", ", missing) + ". Add them to ResultStatus and the API contract.");
    }
}
