using System.Globalization;
using RoomBooking.Models;
using RoomBooking.ViewModels;

namespace RoomBooking.Helpers;

//Display text for a booking, shared by every page that shows one (Dashboard first, My bookings next).
//Controllers call this, so views only print text that is already in campus time.
public static class BookingDisplay
{
    //InvariantCulture gives the same three-letter English names on every machine ("Thu, 1 Oct 2026").
    //en-GB was not used because it shortens September to "Sept".
    public static string DateText(DateTime campusTime) =>
        campusTime.ToString("ddd, d MMM yyyy", CultureInfo.InvariantCulture);

    //A time range with an en dash and no spaces: "14:00–16:00".
    public static string TimeRangeText(DateTime campusStart, DateTime campusEnd) =>
        campusStart.ToString("HH:mm", CultureInfo.InvariantCulture) + "–" + campusEnd.ToString("HH:mm", CultureInfo.InvariantCulture);

    //Who a student booking is "Booked by": the organiser's profile name, never the stored Booking.Name.
    //The booking must be loaded with its OrganiserStudent. A cleared link means the organiser deleted their account.
    public static string OrganiserName(Booking booking) => booking.OrganiserStudent?.Name ?? DeletedUser;

    public const string DeletedUser = "Deleted user";

    /* Whether an ended booking was released because fewer than two members checked in by the deadline.
       The release saves the deadline itself (the start plus 15 minutes) as the ending time, even when it runs later.
       A manual End or a check-out that ends the booking saves the moment it happened, so it is not mistaken for a release. */
    public static bool WasReleased(Booking booking) => booking.EarlyEndedUtc == booking.StartUtc.AddMinutes(15);

    //A course as the Course dropdown shows it: "IT2100 · Database Systems". An unknown code is shown as it is.
    public static string CourseText(string courseCode) =>
        ActivityOptions.Courses.FirstOrDefault(c => c.Code == courseCode) is { } course ? $"{course.Code} · {course.Name}" : courseCode;

    //The Activity row on Check your booking: "Bachelor in IT · IT2100 Database Systems", the programme alone,
    //or null when the booking has no labels.
    public static string? ActivityText(string? programme, string? courseCode)
    {
        if (programme == null) return null;
        var course = courseCode == null ? null : ActivityOptions.Courses.FirstOrDefault(c => c.Code == courseCode);
        return course == null ? programme : $"{programme} · {course.Code} {course.Name}";
    }

    //The Who can join row on Check your booking. The wording follows the two choices on the form.
    public static string VisibilityText(BookingVisibility visibility) => visibility == BookingVisibility.Public
        ? "Public · students can find and join"
        : "Private · only students you invite";

    //Booking -> the _BookingCard model. The booking must be loaded with its Room (the repository queries include it).
    //Times are stored in UTC and converted to campus time here; the date shown is the start date.
    //headingLevel is the card title's level under the page's own headings.
    public static BookingCardModel ToCard(Booking booking, string detailsHref, int headingLevel = 2)
    {
        var campusStart = CampusTimeConversion.TryToConvertToCampusTime(booking.StartUtc);
        var campusEnd = CampusTimeConversion.TryToConvertToCampusTime(booking.EndUtc);

        return new BookingCardModel(
            booking.BookingId,
            booking.Title,
            booking.Room.Name,
            booking.Room.Campus,
            TimeRangeText(campusStart, campusEnd),
            DateText(campusStart),
            detailsHref)
        {
            HeadingLevel = headingLevel
        };
    }
}
