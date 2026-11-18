using Microsoft.AspNetCore.Mvc.Rendering;

namespace RoomBooking.ViewModels;

/* Model for the _ActivityCard partial (Figma Join a room / Activity card): the title, the activity's programme and
   course in one line (null without labels), room and campus on the left, time and date on the right, the seats
   reserved ("5/8 seats reserved") and the action. Every text is already in campus time. */
public record ActivityCardModel(int BookingId, string Title, string? LabelsText, string RoomName, string Campus,
    string TimeText, string DateText, string SeatsText, string ActionLabel, string Href)
{
    public int HeadingLevel { get; init; } = 2;
}

// Model for Activities/Index (Join a room). Built by ActivitiesController; the view only prints it.
// One model serves both layouts: mobile and tablet stack the fields above the cards, desktop has the sidebar.
public class ActivitySearchViewModel
{
    // The search as the page used it: date, start and end are always set here.
    public required ActivitySearchInput Input { get; init; }

    public required IReadOnlyList<SelectListItem> DateOptions { get; init; }
    public required IReadOnlyList<SelectListItem> StartOptions { get; init; }
    public required IReadOnlyList<SelectListItem> EndOptions { get; init; }

    // The desktop sidebar: the month calendar and the filters (hidden on mobile and tablet, where they still travel with the form).
    public required MonthCalendarModel Calendar { get; init; }
    public required RoomFiltersModel Filters { get; init; }

    // False when End is not after Start. The page then shows the field message and no results.
    public bool HasValidTime { get; init; }

    // The matching activities, soonest first. Empty when nothing matches or the search failed.
    public IReadOnlyList<ActivityCardModel> Cards { get; init; } = [];

    // The search could not be loaded: the error banner with Try again, and no cards.
    public bool LoadFailed { get; init; }

    // The result count for screen readers ("2 activities"). Not shown visually, like the other result counts.
    public string CountText { get; init; } = "";

    // "Filters (n)" on mobile and tablet.
    public int ActiveFilterCount { get; init; }

    // Join a room with the same date and times but no filters, and the same search again (Try again).
    public required string ClearFiltersHref { get; init; }
    public required string TryAgainHref { get; init; }

    // The calendar's month, carried as a hidden field so a new search keeps it.
    public IReadOnlyList<KeyValuePair<string, string?>> CarriedFields { get; init; } = [];
}

/* The activity preview and the invitation preview (Figma Join a room / preview, full, conflict, joining, and
   invitation-preview, invite-overlap, invite-expired): the heading and lead, an optional banner, the activity card,
   the note, then the actions. The controllers build every text. */
public record ActivityPreviewPageModel(string Heading, BackLinkModel Back, InfoListModel Card)
{
    public string Lead { get; init; } = "Review the activity before joining.";
    public BannerModel? Banner { get; init; }

    // "Participant details and chat are available after you join." Left out on an expired invitation, which has no actions.
    public bool ShowNote { get; init; } = true;

    /* The main action: a POST form (Join activity, Accept invitation) with the label shown while it is sent
       ("Joining…"). DisabledLabel instead shows a disabled button ("Activity full"). Both null: no main action. */
    public string? PostHref { get; init; }
    public string? PostLabel { get; init; }
    public string? PendingLabel { get; init; }
    public string? DisabledLabel { get; init; }

    // Decline invitation: a link to the same preview with the "Decline invitation?" dialog over it. Null on the activity preview.
    public string? DeclineHref { get; init; }

    // The last button ("Back to activities", "Back to dashboard").
    public required string BackButtonLabel { get; init; }
    public required string BackButtonHref { get; init; }

    // The "Decline invitation?" dialog, and where Keep invitation and Escape go.
    public MessagePanelModel? Dialog { get; init; }
    public string? CloseHref { get; init; }
}

/* A Join a room status page (Figma Join a room / ended, released, not-found, sign-in-required): the back link,
   the heading and lead, then one primary button. */
public record ActivityStatusModel(BackLinkModel? Back, string Heading, string Lead, string ButtonLabel, string ButtonHref);

/* Model for the _InvitationCard partial (Figma Booking / Invitation card), on the Dashboard and the My bookings
   Invitations tab: the booking card's rows with "From" and the organiser's name under the title, then
   Review invitation and Decline. DeclineHref opens the "Decline invitation?" dialog over the same page. */
public record InvitationCardModel(int BookingId, string Title, string OrganiserName, string RoomName, string Campus,
    string TimeText, string DateText, string ReviewHref, string DeclineHref)
{
    public int HeadingLevel { get; init; } = 2;
}
