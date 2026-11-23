using RoomBooking.DTOs;
using RoomBooking.Models;
using RoomBooking.Service;

namespace RoomBooking.Helpers;

/* Subapp 1's form rules for Add booking details and Edit booking, with its messages. Like StudentProfileValidator, it
   only checks: the errors are keyed by the C# field name ("Title", "Invitees[1]"), and the controller turns them into
   the contract's field errors. */
public static class BookingFormValidator
{
    public const string CourseMismatch = "Choose a course from the selected programme.";

    /* Every field in one pass, so the client can show all its messages: the title and description lengths, the date
       and time rules, who can join, and the activity labels. When the date and times pass, they come back in UTC.
       On Edit booking, editing is the saved booking: a date or start it already had is left out of the rules about
       the past (BookingTimeValidator.ValidateEdit), so a booking in progress can still change its title. */
    public static Dictionary<string, string> Validate(BookingDetailsRequest request, DateTime campusNow,
        out DateTime startUtc, out DateTime endUtc, Booking? editing = null)
    {
        var errors = new Dictionary<string, string>();
        if (string.IsNullOrWhiteSpace(request.Title))
            errors["Title"] = "Enter a booking title.";
        else if (request.Title.Length > 80)
            errors["Title"] = "Use 80 characters or fewer.";
        if (request.Description?.Length > 300)
            errors["Description"] = "Use 300 characters or fewer.";

        startUtc = endUtc = default;
        var timeErrors = editing == null
            ? BookingTimeValidator.Validate(request.Date, request.Start, request.End, campusNow)
            : BookingTimeValidator.ValidateEdit(request.Date, request.Start, request.End, campusNow,
                CampusTimeConversion.TryToConvertToCampusTime(editing.StartUtc));
        foreach (var error in timeErrors)
            errors[error.Field.ToString()] = error.Message;
        if (timeErrors.Count == 0)
        {
            // Only a time inside a clock change at night fails, which the 08:00–22:00 lists never reach.
            if (!CampusTimeConversion.TryConvertToUtc(request.Date!.Value.ToDateTime(request.Start!.Value), out startUtc))
                errors["Start"] = "This time doesn't exist on that date. Choose another time.";
            if (!CampusTimeConversion.TryConvertToUtc(request.Date!.Value.ToDateTime(request.End!.Value), out endUtc))
                errors["End"] = "This time doesn't exist on that date. Choose another time.";
        }

        if (request.Visibility is not BookingVisibility visibility || !Enum.IsDefined(visibility))
            errors["Visibility"] = "Choose who can join.";
        if (request.ActivityProgramme != null && !ActivityOptions.Programmes.Contains(request.ActivityProgramme))
            errors["ActivityProgramme"] = "Choose a programme from the list.";
        else if (!ActivityOptions.IsValid(request.ActivityProgramme, request.CourseCode))
            errors["CourseCode"] = CourseMismatch;
        return errors;
    }

    /* The invitees, as on Subapp 1's Review: a message beside each student the booking service refused, by their place
       in the list (Invitees[1]). When every student is fine, one message under the list if the group doesn't fit the
       room. The organiser takes one seat. */
    public static Dictionary<string, string> InviteeErrors(IReadOnlyDictionary<int, InviteeProblem> problems,
        int inviteeCount, int capacity)
    {
        var errors = problems.ToDictionary(problem => $"Invitees[{problem.Key}]", problem => problem.Value switch
        {
            InviteeProblem.Repeated => "You've already added this student.",
            InviteeProblem.Organiser => "You're already in this booking.",
            _ => "No student uses this email."
        });
        if (errors.Count == 0 && 1 + inviteeCount > capacity)
            errors["Invitees"] = SeatsMessage(capacity);
        return errors;
    }

    // The organiser takes one seat, so the room's capacity is the whole group.
    public static string SeatsMessage(int capacity) => $"Only {capacity} people fit in this room.";
}
