using Microsoft.EntityFrameworkCore;
using RoomBooking.Models;

namespace RoomBooking.DAL;

public static class DBInit
{
    
    public static void Seed(IApplicationBuilder appBuilder)
    {
        using var serviceScope = appBuilder.ApplicationServices.CreateScope();
        RoomBookingDbContext db = serviceScope.ServiceProvider.GetRequiredService<RoomBookingDbContext>();
        db.Database.EnsureDeleted();
        //For ever dotnet run program.cs, the db is deleted and created, so any changes on the application will not persist, for next run.
        db.Database.EnsureCreated();
        //The following are SAMPLE DATA for both Room and Bookings entities 
        if (!db.Rooms.Any())
        {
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
                }
            };
            db.AddRange(rooms);
            db.SaveChanges();
        }

        //Getting id for both directly 
        var roomA204 = db.Rooms.First(r => r.Name == "A-204");
        var roomA206 = db.Rooms.First(r => r.Name == "A-206");
        
        if (!db.Bookings.Any())
        {

            var bookings = new List<Booking>
            {
                new Booking
                {
                    RoomId = roomA204.RoomId,
                    Title = "Database revision",
                    Description = "Review exercises from week 2",
                    StartUtc = new DateTime(2026, 10, 1, 14, 0, 0, DateTimeKind.Utc), //double check
                    EndUtc = new DateTime(2026, 10, 1, 16, 0, 0, DateTimeKind.Utc),
                }, 
                new Booking
                {
                    RoomId = roomA206.RoomId,
                    Title = "Network and Cloudbased system revision",
                    Description = "Review exercises from week 4",
                    StartUtc = new DateTime(2026, 10, 1, 09, 0, 0, DateTimeKind.Utc), //not utc
                    EndUtc = new DateTime(2026, 10, 1, 10, 30, 0, DateTimeKind.Utc),
                }
            };
            db.AddRange(bookings);
            db.SaveChanges();
        }
    }
}