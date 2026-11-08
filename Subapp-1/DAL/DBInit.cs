using System.Globalization;
using Microsoft.EntityFrameworkCore;
using RoomBooking.Helpers;
using RoomBooking.Models;

namespace RoomBooking.DAL;

public static class DBInit
{
    private const string Campus = "Willow Campus";
    private const string SampleStudent = "Sample student"; //Other students' bookings, only there to fill the Book a room timeline.
    private const string CampusServices = "Campus services"; //Organiser shown for teaching, exam and maintenance blocks.

    public static async Task Seed(IApplicationBuilder appBuilder)
    {
        using var serviceScope = appBuilder.ApplicationServices.CreateScope();
        RoomBookingDbContext db = serviceScope.ServiceProvider.GetRequiredService<RoomBookingDbContext>();
        db.Database.Migrate();

        //Startup order (Phase 02 spec overview): migrations, then rooms and bookings, then demo accounts/profiles and booking owners.
        //Only the rooms and bookings step is skipped on later runs. The steps after it must also run when rooms already exist.
        SeedRoomsAndBookings(db);
        //Demo accounts and their Student profiles. Identity's password hashing is async, so Seed is async too.
        var logger = serviceScope.ServiceProvider.GetRequiredService<ILoggerFactory>().CreateLogger(typeof(DBInit));
        await DemoAccounts.Seed(appBuilder.ApplicationServices, logger);
        //TODO: linking the sample bookings to their owners (S02T06). Remove this line once it exists.
    }

    private static void SeedRoomsAndBookings(RoomBookingDbContext db)
    {
        if (db.Rooms.Any()) return; //Check Rooms because it only is R out of the CRUD, the other entities can be CUD so doing it for them can create duplicates
       // This means sample data for rooom are created on the first run. 
       //What users do now is not undone, and only way sample data is recreated is if we delete the .db file. 

        //The following are SAMPLE DATA for both Room and Bookings entities. They match the Subapp 1 prototypes in Figma.
        var a204 = new Room { Name = "A-204", Campus = Campus, Building = "Building A", Floor = 2, Capacity = 6, Equipment = [EquipmentOptions.Whiteboard, EquipmentOptions.Display] };
        var a206 = new Room { Name = "A-206", Campus = Campus, Building = "Building A", Floor = 2, Capacity = 8, Equipment = [EquipmentOptions.Whiteboard, EquipmentOptions.Projector] };
        var b101 = new Room { Name = "B-101", Campus = Campus, Building = "Building B", Floor = 1, Capacity = 4, Equipment = [EquipmentOptions.Display, EquipmentOptions.PowerOutlets] };
        var b103 = new Room { Name = "B-103", Campus = Campus, Building = "Building B", Floor = 1, Capacity = 10, Equipment = [EquipmentOptions.Whiteboard, EquipmentOptions.Projector] };
        var b105 = new Room { Name = "B-105", Campus = Campus, Building = "Building B", Floor = 1, Capacity = 6, Equipment = [EquipmentOptions.PowerOutlets, EquipmentOptions.Blackboard] };

        db.AddRange(a204, a206, b101, b103, b105);
        db.SaveChanges();

        //Booking days are relative to the campus date on the first run, so the Upcoming tab is never empty at demo time.
        var today = DateOnly.FromDateTime(CampusTimeConversion.TryToConvertToCampusTime(DateTime.UtcNow));

        var bookings = new List<Booking>();
        //Start and end are campus clock times such as "13:30". Bookings start and end on :00 or :30, like the form times.
        void AddBooking(Room room, string title, string name, string? description, int dayOffset, string start, string end, BookingType type = BookingType.StudentBooking)
        {
            var day = today.AddDays(dayOffset);
            if (!CampusTimeConversion.TryConvertToUtc(day.ToDateTime(TimeOnly.ParseExact(start, "HH:mm", CultureInfo.InvariantCulture)), out var startUtc)
                || !CampusTimeConversion.TryConvertToUtc(day.ToDateTime(TimeOnly.ParseExact(end, "HH:mm", CultureInfo.InvariantCulture)), out var endUtc))
            {
                return; //Only times inside a summer/winter time change can fail, and none of these are.
            }
            bookings.Add(new Booking { RoomId = room.RoomId, Title = title, Name = name, Description = description, StartUtc = startUtc, EndUtc = endUtc, Type = type });
        }

        //The demo student's bookings (My bookings).
        AddBooking(a204, "Database revision", DemoStudent.Name, "Review exercises from week 2.", 0, "14:00", "16:00");
        AddBooking(b103, "Project planning", DemoStudent.Name, null, 1, "10:00", "11:30");
        AddBooking(a206, "Exam preparation", DemoStudent.Name, null, 4, "12:00", "15:00");
        AddBooking(a206, "Web development practice", DemoStudent.Name, null, -2, "10:00", "11:00"); //Past booking, so the Past tab has content.

        //Other students' bookings today, shown as Booked on the timeline. Titles from D05 (the sample-booking table in the student profile review).
        AddBooking(a204, "Exam revision", SampleStudent, null, 0, "09:00", "10:30");
        AddBooking(a206, "Group project", SampleStudent, null, 0, "10:00", "11:30");
        AddBooking(b101, "Algorithms revision", SampleStudent, null, 0, "08:00", "09:00");
        AddBooking(b105, "Nursing study group", SampleStudent, null, 0, "09:30", "12:00");
        AddBooking(a206, "Nursing reading club", SampleStudent, null, 0, "13:30", "15:30");

        //Campus blocks today, shown as Unavailable on the timeline. They use the same overlap check as bookings.
        AddBooking(a204, "Maintenance", CampusServices, null, 0, "12:00", "13:00", BookingType.Maintenance);
        AddBooking(b101, "Exam", CampusServices, null, 0, "15:00", "18:00", BookingType.Exam);
        AddBooking(b103, "Teaching", CampusServices, null, 0, "11:00", "12:30", BookingType.Teaching);

        db.AddRange(bookings);
        db.SaveChanges();
    }
}
