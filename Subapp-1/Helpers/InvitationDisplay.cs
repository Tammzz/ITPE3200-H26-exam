using RoomBooking.Models;
using RoomBooking.ViewModels;

namespace RoomBooking.Helpers;

// Display text for invitations, shared by the Dashboard, the My bookings Invitations tab and the invitation preview.
public static class InvitationDisplay
{
    public const string Declined = "Invitation declined";

    // Invite students on the Members tab with an empty email. The browser shows it too, before the form is sent.
    public const string EmailRequired = "Enter the student’s email address.";

    /* An invitation as a card. The participant row must be loaded with its booking, the booking's room and its
       organiser (GetActiveInvitations does). A deleted organiser shows as "Deleted user". */
    public static InvitationCardModel ToCard(BookingParticipant invitation, string reviewHref, string declineHref, int headingLevel = 2)
    {
        var booking = invitation.Booking;
        var start = CampusTimeConversion.TryToConvertToCampusTime(booking.StartUtc);
        var end = CampusTimeConversion.TryToConvertToCampusTime(booking.EndUtc);
        return new InvitationCardModel(booking.BookingId, booking.Title, BookingDisplay.OrganiserName(booking),
            booking.Room.Name, booking.Room.Campus, BookingDisplay.TimeRangeText(start, end), BookingDisplay.DateText(start),
            reviewHref, declineHref)
        {
            HeadingLevel = headingLevel
        };
    }

    /* The "Decline invitation?" dialog (Figma Join a room / decline-confirm): the booking in two lines, what declining
       does, then Decline invitation as a POST form and Keep invitation as a link back. The booking must be loaded with
       its room and organiser. */
    public static MessagePanelModel DeclineDialog(Booking booking, string postHref, string keepHref)
    {
        var start = CampusTimeConversion.TryToConvertToCampusTime(booking.StartUtc);
        var end = CampusTimeConversion.TryToConvertToCampusTime(booking.EndUtc);
        return new MessagePanelModel(MessagePanelType.Dialog, "Decline invitation?",
            $"This releases your reserved seat. {BookingDisplay.OrganiserName(booking)} can invite you again.")
        {
            TitleId = "decline-dialog-title",
            FocusTitle = true,
            Details = [$"{booking.Title} · {booking.Room.Name}", $"{BookingDisplay.DateText(start)} · {BookingDisplay.TimeRangeText(start, end)}"],
            PrimaryAction = new MessageActionModel("Decline invitation", postHref, IsPost: true),
            SecondaryAction = new MessageActionModel("Keep invitation", keepHref)
        };
    }
}
