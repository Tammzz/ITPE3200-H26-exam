namespace RoomBooking.ViewModels;

// Model for the _BackLink partial. Label is the name of the page the link goes back to
// (for example "Dashboard" or "My bookings"); Href is that page's address.
public record BackLinkModel(string Label, string Href);
