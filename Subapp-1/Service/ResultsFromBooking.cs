namespace RoomBooking.Service;

public enum ResultsFromBooking
{
    Success, //Operations succeeded
    Clash, // For instance booking overlap 
    NotFoundRoom, // for instance invalid room id
    BookingNotFound, // BookingId was not found, therefore booking not found. 
    InvalidTimeRange // EndUtc is not after StartUtc, or a time is not on :00 or :30. Form validation shows the message; this is the service-side guard.
    
    // InPast, this is for when user tries to filter a time that is in the past for instance if current time is 3pm, and user tries 1 pm to 2pm even though the time is 3pm. 




}