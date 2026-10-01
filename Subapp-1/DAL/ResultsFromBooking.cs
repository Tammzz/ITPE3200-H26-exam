namespace RoomBooking.DAL;

public enum ResultsFromBooking
{
    Success, //Operations succeeded
    Clash, // For instance booking overlap 
    NotFoundRoom, // for instance invalid room id
    BookingNotFound // BookingId was not found, therefore booking not found. 

//Potentially add an Error, so we instead of throwing to the controller, we return an Error if it's a server problem. For now we are using throws as seen in the repos 



}