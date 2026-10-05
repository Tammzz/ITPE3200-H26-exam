namespace RoomBooking.ViewModels;

// Model for the _Heading partial: a real h1, h2 or h3 chosen by Level, styled by CssClass.
// Shared partials use it so the same component can be the page heading on one page and a
// sub-heading on another. Id is optional (for aria-labelledby or aria-describedby).
public record HeadingModel(int Level, string Text, string CssClass, string? Id = null)
{
    // The heading takes focus when the page loads (a dialog's title): tabindex="-1" and autofocus.
    // It is not a tab stop.
    public bool TakesFocus { get; init; }
}
