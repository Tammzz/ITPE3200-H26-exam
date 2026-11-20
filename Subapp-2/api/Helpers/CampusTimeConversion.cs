
namespace RoomBooking.Helpers;

public static class CampusTimeConversion
{
    //This is the campuses time zone, so it takes account for both Winter and Summer offset as well.  
    public static readonly TimeZoneInfo CampusTimeZone = TimeZoneInfo.FindSystemTimeZoneById("Europe/Oslo");

    public static bool TryConvertToUtc(DateTime campusTimes, out DateTime utcTime) //What ever variable here is sent in as Out will be stored depending on the condition results
    {
        //We now get the local time, where its raw essentially due to Unspecified. 
        var localTime = DateTime.SpecifyKind(campusTimes, DateTimeKind.Unspecified);
        if (CampusTimeZone.IsAmbiguousTime(localTime) || CampusTimeZone.IsInvalidTime(localTime))
        {
            utcTime = default;
            return false;
        }
        utcTime = TimeZoneInfo.ConvertTimeToUtc(localTime, CampusTimeZone);   // Here the conversion happens, and converTimeToUtc will handle the correct offset depending on season
        return true;
    }

    public static DateTime TryToConvertToCampusTime(DateTime inUtcTime)
    {
        var utcTime = DateTime.SpecifyKind(inUtcTime, DateTimeKind.Utc); //Because when this time arrives from the Db, the Utc label is lost, we give it the label back here. 
        return TimeZoneInfo.ConvertTimeFromUtc(utcTime, CampusTimeZone);
    }
    public static (DateTime StartTimeUtc, DateTime EndTimeUtc) CampusDayTimelineRange(DateOnly date)
    {
        var chosenDay = date.ToDateTime(TimeOnly.MinValue);
        var nextDayStartingTime = date.AddDays(1).ToDateTime(TimeOnly.MinValue);
        return (TimeZoneInfo.ConvertTimeToUtc(chosenDay, CampusTimeZone), TimeZoneInfo.ConvertTimeToUtc(nextDayStartingTime, CampusTimeZone));
        
    }


}