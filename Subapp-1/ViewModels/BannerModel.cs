namespace RoomBooking.ViewModels;

// The three banner types in Figma (Feedback / Banner). Error blocks the user, Warning asks them
// to check something, Information is neutral help. Confirmations use the toast instead.
public enum BannerType
{
    Error,
    Warning,
    Information
}

// Model for the _Banner partial: one sentence that says what happened and what to do next.
public record BannerModel(BannerType Type, string Message)
{
    /* Optional link inside the sentence: the first place LinkText appears in Message becomes a link to LinkHref
       ("Check out in My bookings first."). Both are needed; a message without LinkText stays plain text. */
    public string? LinkText { get; init; }
    public string? LinkHref { get; init; }
}
