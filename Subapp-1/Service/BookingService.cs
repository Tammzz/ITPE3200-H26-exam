namespace RoomBooking.Service;

using RoomBooking.DAL;
using RoomBooking.Models;
using RoomBooking.Helpers;


public class BookingService : IBookingService
{
    private readonly IBookingRepository _bookingDb;
    private readonly IRoomRepository _roomDb;
    private readonly IParticipantRepository _participantDb;
    private readonly IEndingService _ending;

    public BookingService(
        IBookingRepository bookingDb,
        IRoomRepository roomDb,
        IParticipantRepository participantDb,
        IEndingService ending)
    {
        _bookingDb = bookingDb;
        _roomDb = roomDb;
        _participantDb = participantDb;
        _ending = ending;
    }

    //Bookings start and end on the hour or half hour, so the shortest booking is 30 minutes.
    //Oslo is a whole number of hours from UTC, so checking the UTC minutes is the same as checking campus time.
    private static bool IsValidTimeRange(DateTime startUtc, DateTime endUtc)
    {
        static bool OnHalfHour(DateTime t) => t.Minute % 30 == 0 && t.Second == 0 && t.Millisecond == 0;
        return endUtc > startUtc && OnHalfHour(startUtc) && OnHalfHour(endUtc);
    }

    //Private or Public, and a programme/course pair from D04 (spec 05). The form should stop a bad value first; this is the service-side guard.
    private static bool IsValidActivity(Booking booking) =>
        Enum.IsDefined(booking.Visibility) && ActivityOptions.IsValid(booking.ActivityProgramme, booking.CourseCode);
        //The Enum.IsDefined captures if one enters a visibility that is nor private or public, as only 0 which is private and 1 Public exist in our visibility class. 

    public async Task<ResultsFromBooking> TryCreateBooking(Booking booking)
    {

        if (!IsValidTimeRange(booking.StartUtc, booking.EndUtc)) return ResultsFromBooking.InvalidTimeRange; ////The overlap check below only works for a valid range.
        if (!IsValidActivity(booking)) return ResultsFromBooking.InvalidActivity;
        
        // if(booking.StartUtc <= currentUtc) return ResultsFromBooking.InPast() the currentUtc would be a value passed from the controller to the service. 
        //Not necessary to implement how the view handles this now, this can be done after the more imperative tasks are done. 

        await using var transaction = await _bookingDb.StartTransaction(); //used to start and can use the var later to commit transaction. Transaction is for avoiding raceconflict situations when booking
        await _ending.ProcessDueReleasesInTransaction(DateTime.UtcNow);
        var room = await _roomDb.GetRoomWithBookings(booking.RoomId, booking.StartUtc, booking.EndUtc);
        if (room == null) return ResultsFromBooking.NotFoundRoom;
        bool checkBookingOverlap = room.Bookings.Any(b =>
             b.StartUtc < booking.EndUtc && (b.EarlyEndedUtc ?? b.EndUtc) > booking.StartUtc
            );
        if (checkBookingOverlap) return ResultsFromBooking.Clash;

        await _bookingDb.Create(booking);
        //The organiser is a member too, so they take one seat, can check in and appear in the member list (spec 05).
        //Saved in the same transaction as the booking: if this fails, the booking is not saved either.
        if (booking.OrganiserStudentId is int organiserId)
        {
            await _participantDb.AddParticipation(new BookingParticipant
            {
                BookingId = booking.BookingId, // BookingId of the booking, linking to the Booking entity.
                StudentId = organiserId, // StudentId of the organiser, linking to the Student entity.
                Status = ParticipantStatus.Joined, // The organiser is automatically considered to have joined the booking.
                JoinedUtc = DateTime.UtcNow // The time the organiser joined the booking, set to the current UTC time.
            });
        }
        await transaction.CommitAsync(); // the staged data is actually applied to the db
        return ResultsFromBooking.Success;
    }
    
    public async Task<ResultsFromBooking> TryUpdateBooking(Booking booking)
    {
        if (!IsValidTimeRange(booking.StartUtc, booking.EndUtc)) return ResultsFromBooking.InvalidTimeRange;
        if (!IsValidActivity(booking)) return ResultsFromBooking.InvalidActivity;
        
        // if(booking.StartUtc <= currentUtc) return ResultsFromBooking.InPast() the currentUtc would be a value passed from the controller to the service. 
        //Not necessary to implement how the view handles this now, this can be done after the more imperative tasks are done. 
        
        await using var transaction = await _bookingDb.StartTransaction(); //used to start and can use the var later to commit transaction. Transaction is for avoiding raceconflict situations when booking
        await _ending.ProcessDueReleasesInTransaction(DateTime.UtcNow);
        var isExisting = await _bookingDb.FindBookingById(booking.BookingId);
        if (isExisting == null) return ResultsFromBooking.BookingNotFound;
        var room = await _roomDb.GetRoomWithBookings(booking.RoomId, booking.StartUtc, booking.EndUtc);
        if (room == null) return ResultsFromBooking.NotFoundRoom;
          bool checkBookingOverlap = room.Bookings.Any(b => booking.BookingId!=b.BookingId &&  // skips the booking being edited so we do not get clash for a say description change  
               b.StartUtc < booking.EndUtc && (b.EarlyEndedUtc ?? b.EndUtc) > booking.StartUtc
            );
        if (checkBookingOverlap) return ResultsFromBooking.Clash;

        await _bookingDb.Update(booking);
        await transaction.CommitAsync();
        return ResultsFromBooking.Success;
    }
}
