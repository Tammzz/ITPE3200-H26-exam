using Microsoft.EntityFrameworkCore;
using RoomBooking.Helpers;
using RoomBooking.Models;

namespace RoomBooking.DAL;

public static class DBInit
{
    public static void Seed(IApplicationBuilder appBuilder)
    {
        using var serviceScope = appBuilder.ApplicationServices.CreateScope();
        RoomBookingDbContext db = serviceScope.ServiceProvider.GetRequiredService<RoomBookingDbContext>();
        bool isCreated = db.Database.EnsureCreated();
        if (!isCreated) return; // This means sample data are created on the first run, and after that if its deleted, in the next run it is not there anymore like normal data.
                                //What users do now is not undone, and only way sample data is recreated is if we delete the .db file. 

        //The following are SAMPLE DATA for both Room and Bookings entities 
        var rooms = new List<Room>
            {
                new Room
                {
                    Name = "A-204",
                    Building = "Building A",
                    Floor = 2,
                    Capacity = 6,
                    Equipment = ["Whiteboard", "Display"]
                },
                new Room
                {
                    Name = "A-206",
                    Building = "Building A",
                    Floor = 2,
                    Capacity = 4,
                    Equipment = ["Whiteboard"]
                },
        };
        db.AddRange(rooms);
        db.SaveChanges();

        //Getting id for both directly 
        var roomA204 = db.Rooms.First(r => r.Name == "A-204");
        var roomA206 = db.Rooms.First(r => r.Name == "A-206");

        if(!CampusTimeConversion.TryConvertToUtc(new DateTime(2026, 10, 3, 14, 0, 0), out var startTimeForBooking1)
        || !CampusTimeConversion.TryConvertToUtc(new DateTime(2026, 10, 3, 16, 0, 0), out var endTimeForBooking1) 
        || !CampusTimeConversion.TryConvertToUtc(new DateTime(2026, 10, 4, 12, 0, 0), out var startTimeForBooking2)
        || !CampusTimeConversion.TryConvertToUtc(new DateTime(2026, 10, 4, 13, 0, 0), out var endTimeForBooking2))
        {
            return;  
        }

        var bookings = new List<Booking>
            {
                new Booking
                {
                    RoomId = roomA204.RoomId,
                    Name = "Miya Cruz",
                    Title = "Database revision",
                    Description = "Review exercises from week 2",
                    StartUtc = startTimeForBooking1,
                    EndUtc = endTimeForBooking1,
                },
                new Booking
                {
                    RoomId = roomA206.RoomId,
                    Name = "John Doe",
                    Title = "Network and Cloudbased system revision",
                    Description = "Review exercises from week 4",
                    StartUtc = startTimeForBooking2,
                    EndUtc = endTimeForBooking2,
                }
            };

        db.AddRange(bookings);
        db.SaveChanges();
    }
}
