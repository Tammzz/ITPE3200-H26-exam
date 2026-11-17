namespace RoomBooking.Service;

public enum ResultsFromBooking
{
    Success, //Operations succeeded
    Clash, // For instance booking overlap 
    NotFoundRoom, // for instance invalid room id
    BookingNotFound, // BookingId was not found, therefore booking not found. 
    InvalidTimeRange, // EndUtc is not after StartUtc, or a time is not on :00 or :30. Form validation shows the message; this is the service-side guard.
    InvalidActivity, // The visibility is not Private or Public, or the programme/course pair is not a D04 combination. The form should stop this first.
    RoomOrTimeChangeRefused, // D08: the room, date or time cannot change. The booking has started, someone has checked in, the new start has passed, the room is too small for everyone holding a seat, or the organiser or a joined member is busy then.
    InvalidInvitees, // An invitee email is not usable. CheckInvitees tells the form which one. Nothing was saved.
    TooManyInvitees, // The organiser and the invitees do not fit in the room. Nothing was saved.
    OrganiserBusy // D20: the organiser is an active member of another booking at that time. Nothing was saved.
    




}