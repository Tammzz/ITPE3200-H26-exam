namespace RoomBooking.ViewModels;

// Model for the _DateStepper partial (Figma Navigation / Date stepper) and the Today button next to it.
// Each address is Book a room on another day with the rest of the search kept.
// PreviousHref is null when the chosen date is today, because a past day cannot be booked.
public record DateStepperModel(string DateText, string? PreviousHref, string NextHref, string TodayHref);

// Model for the _RoomPager partial (Figma Navigation / Room pager): the previous and next page of room columns.
// A null address means there is no page on that side, which is shown as a disabled button.
public record RoomPagerModel(string? PreviousHref, string? NextHref);
