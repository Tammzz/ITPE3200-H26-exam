using System.Globalization;
using Microsoft.EntityFrameworkCore;
using RoomBooking.Helpers;
using RoomBooking.Models;

namespace RoomBooking.DAL;

public static class DBInit
{
    private const string Campus = "Willow Campus";
    /* Booking.Name values from before bookings had organisers. The owner mapping below uses them to recognise untouched samples
       in an older database. ClearOrganiserNames then empties them, because "Booked by" now comes from the organiser's profile. */
    private const string DemoStudentName = "Miya Cruz";
    private const string SampleStudent = "Sample student"; //Other students' bookings, only there to fill the Book a room timeline.
    private const string CampusServices = "Campus services"; //Organiser shown for teaching, exam and maintenance blocks.

    //The sample-booking table in the student profile review. OldTitle is the title in a database file created before the samples were renamed.
    private static readonly (int BookingId, string Room, string OldTitle, string Title, string OldName, string OwnerEmail)[] SampleOwners =
    [
        (1, "A-204", "Database revision", "Database revision", DemoStudentName, "student-01@alderwick.edu"),
        (2, "B-103", "Project planning", "Project planning", DemoStudentName, "student-01@alderwick.edu"),
        (3, "A-206", "Exam preparation", "Exam preparation", DemoStudentName, "student-01@alderwick.edu"),
        (4, "A-206", "Group study", "Web development practice", DemoStudentName, "student-01@alderwick.edu"),
        (5, "A-204", "Group study", "Exam revision", SampleStudent, "student-03@alderwick.edu"),
        (6, "A-206", "Group study", "Group project", SampleStudent, "student-02@alderwick.edu"),
        (7, "B-101", "Group study", "Algorithms revision", SampleStudent, "student-04@alderwick.edu"),
        (8, "B-105", "Group study", "Nursing study group", SampleStudent, "student-05@alderwick.edu"),
        (9, "A-206", "Group study", "Nursing reading club", SampleStudent, "student-02@alderwick.edu"),
        (13, "B-105", "Academic writing practice", "Academic writing practice", SampleStudent, "student-05@alderwick.edu"), //Added by D19, new databases only.
    ];

    //Demo account emails (DemoAccounts), for the members table below.
    private const string Miya = "student-01@alderwick.edu";
    private const string Alex = "student-02@alderwick.edu";
    private const string Idris = "student-03@alderwick.edu";
    private const string Jonas = "student-04@alderwick.edu";
    private const string Sara = "student-05@alderwick.edu";

    /* D19 in the student profile review: members, pending invitations and messages on the samples. These rows skip the
       joining rules, so the table keeps them itself: no student has overlapping memberships and no booking goes over capacity.
       Messages are listed oldest first. */
    private static readonly (int BookingId, string[] Members, string[] Invitees, (string Sender, string Text)[] Messages)[] SampleMembers =
    [
        (1, [Jonas, Sara], [Idris],
        [
            (Sara, "Hi all! I'll bring the week 2 exercise sheet."),
            (Jonas, "I'll bring my notes on normalisation."),
            (Miya, "Great. A-204 is ours until 16:00."),
            (Sara, "See you at 14:00.")
        ]),
        (2, [], [Alex, Idris], []),
        (3, [Jonas], [Sara],
        [
            (Miya, "Bring two past exam papers each."),
            (Jonas, "Will do. I'll print last year's paper.")
        ]),
        (4, [Jonas], [],
        [
            (Miya, "Let's finish the form validation exercise."),
            (Jonas, "I've pushed my version to the course repository."),
            (Miya, "Thanks, see you in A-206.")
        ]),
        (6, [Jonas], [],
        [
            (Alex, "Agenda: split the report into sections."),
            (Jonas, "I'll take the method section.")
        ]),
        (7, [Miya], [], []),
        (8, [], [Miya], []),
        (9, [], [], [(Alex, "Welcome! Bring one article you'd like to discuss.")]),
        (13, [], [Miya], []),
    ];

    public static async Task Seed(IApplicationBuilder appBuilder)
    {
        using var serviceScope = appBuilder.ApplicationServices.CreateScope();
        RoomBookingDbContext db = serviceScope.ServiceProvider.GetRequiredService<RoomBookingDbContext>();
        db.Database.Migrate();

        //Startup order (Phase 02 spec overview): migrations, then rooms and bookings, then demo accounts/profiles and booking owners.
        //Only the rooms and bookings step is skipped on later runs. The steps after it must also run when rooms already exist.
        var newDatabase = SeedRoomsAndBookings(db);
        //Demo accounts and their Student profiles. Identity's password hashing is async, so Seed is async too.
        var logger = serviceScope.ServiceProvider.GetRequiredService<ILoggerFactory>().CreateLogger(typeof(DBInit));
        await DemoAccounts.Seed(appBuilder.ApplicationServices, logger);
        var students = serviceScope.ServiceProvider.GetRequiredService<IStudentRepository>();
        //Links the sample bookings to those accounts. Runs on every startup; a second run changes nothing.
        await MapSampleBookingOwners(db, students, logger);
        //Runs after the owner mapping, which still needs the old names. A second run changes nothing.
        await ClearOrganiserNames(db);
        //Members, invitations and messages on the samples (D19). Only on a new database, because these rows skip the joining rules.
        if (newDatabase) await SeedSampleMembers(db, students, logger, DateTime.UtcNow);
    }

    /* Empties the names copied into Booking.Name on student bookings. The booking pages show the organiser's profile name instead,
       so a deleted account's old name is not kept on its bookings. Campus blocks keep "Campus services".
       An unowned sample keeps its name, so the owner mapping can still recognise it once its demo account exists. */
    private static async Task ClearOrganiserNames(RoomBookingDbContext db)
    {
        var sampleIds = SampleOwners.Select(s => s.BookingId).ToList();
        await db.Bookings
            .Where(b => b.Type == BookingType.StudentBooking && b.Name != ""
                && (b.OrganiserStudentId != null || !sampleIds.Contains(b.BookingId)))
            .ExecuteUpdateAsync(setters => setters.SetProperty(b => b.Name, ""));
    }

    //Returns true when it created the rooms and bookings, which only happens on a new database.
    private static bool SeedRoomsAndBookings(RoomBookingDbContext db)
    {
        if (db.Rooms.Any()) return false; //Check Rooms because it only is R out of the CRUD, the other entities can be CUD so doing it for them can create duplicates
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
        //programme, course and visibility come from the sample-booking table. A new database gets them here;
        //an existing one got them from the AddActivityFields migration, because this seed only runs when there are no rooms.
        void AddBooking(Room room, string title, string name, string? description, int dayOffset, string start, string end,
            BookingType type = BookingType.StudentBooking, string? programme = null, string? course = null,
            BookingVisibility visibility = BookingVisibility.Private)
        {
            var day = today.AddDays(dayOffset);
            if (!CampusTimeConversion.TryConvertToUtc(day.ToDateTime(TimeOnly.ParseExact(start, "HH:mm", CultureInfo.InvariantCulture)), out var startUtc)
                || !CampusTimeConversion.TryConvertToUtc(day.ToDateTime(TimeOnly.ParseExact(end, "HH:mm", CultureInfo.InvariantCulture)), out var endUtc))
            {
                return; //Only times inside a summer/winter time change can fail, and none of these are.
            }
            bookings.Add(new Booking { RoomId = room.RoomId, Title = title, Name = name, Description = description, StartUtc = startUtc, EndUtc = endUtc, Type = type,
                ActivityProgramme = programme, CourseCode = course, Visibility = visibility });
        }

        //The demo student's bookings (My bookings).
        AddBooking(a204, "Database revision", DemoStudentName, "Review exercises from week 2.", 0, "14:00", "16:00",
            programme: StudentProfileOptions.BachelorInIT, course: "IT2100");
        AddBooking(b103, "Project planning", DemoStudentName, null, 1, "10:00", "11:30");
        AddBooking(a206, "Exam preparation", DemoStudentName, null, 4, "12:00", "15:00");
        AddBooking(a206, "Web development practice", DemoStudentName, null, -2, "10:00", "11:00", //Past booking, so the Past tab has content.
            programme: StudentProfileOptions.BachelorInIT, course: "IT2200");

        //Other students' bookings today, shown as Booked on the timeline. Titles from D05 (the sample-booking table in the student profile review).
        AddBooking(a204, "Exam revision", SampleStudent, null, 0, "09:00", "10:30");
        AddBooking(a206, "Group project", SampleStudent, null, 0, "10:00", "11:30");
        AddBooking(b101, "Algorithms revision", SampleStudent, null, 0, "08:00", "09:00", programme: StudentProfileOptions.BachelorInIT,
            visibility: BookingVisibility.Public);
        AddBooking(b105, "Nursing study group", SampleStudent, null, 0, "09:30", "12:00", programme: StudentProfileOptions.Nursing);
        AddBooking(a206, "Nursing reading club", SampleStudent, null, 0, "13:30", "15:30", programme: StudentProfileOptions.Nursing,
            visibility: BookingVisibility.Public);

        //Campus blocks today, shown as Unavailable on the timeline. They use the same overlap check as bookings.
        AddBooking(a204, "Maintenance", CampusServices, null, 0, "12:00", "13:00", BookingType.Maintenance);
        AddBooking(b101, "Exam", CampusServices, null, 0, "15:00", "18:00", BookingType.Exam);
        AddBooking(b103, "Teaching", CampusServices, null, 0, "11:00", "12:30", BookingType.Teaching);

        //A later invitation for the demo student (D19). Added last, so the earlier samples keep their BookingIds.
        AddBooking(b105, "Academic writing practice", SampleStudent, null, 2, "13:00", "14:30");

        db.AddRange(bookings);
        db.SaveChanges();

        /* Sample bookings follow their scheduled times only. Nobody checks in to them, so the attendance deadline would release
           today's samples 15 minutes after they start (spec 05). AttendanceRulesApply has a database default of true, so EF Core
           skips a false value when adding a booking. ExecuteUpdate writes it directly. */
        var sampleIds = bookings.Select(b => b.BookingId).ToList();
        db.Bookings.Where(b => sampleIds.Contains(b.BookingId))
            .ExecuteUpdate(setters => setters.SetProperty(b => b.AttendanceRulesApply, false));
        return true;
    }

    private static async Task MapSampleBookingOwners(RoomBookingDbContext db, IStudentRepository students, ILogger logger)
    {
        foreach (var sample in SampleOwners)
        {
            var booking = await db.Bookings.Include(b => b.Room).FirstOrDefaultAsync(b => b.BookingId == sample.BookingId);

            //Only an untouched, unowned sample counts. Anything else is left as it is.
            if (booking == null || booking.OrganiserStudentId != null || booking.Type != BookingType.StudentBooking
                || booking.Room.Name != sample.Room || booking.Name != sample.OldName
                || (booking.Title != sample.OldTitle && booking.Title != sample.Title)) continue;

            var owner = await students.FindStudentByEmail(sample.OwnerEmail);
            if (owner == null)
            {
                logger.LogWarning("[DBInit] Sample booking {BookingId} was not mapped: its demo account is missing", sample.BookingId);
                continue;
            }

            // Sample booking is owned by demo account, and organiser is a member by default.
            booking.OrganiserStudentId = owner.StudentId;
            booking.Title = sample.Title;
            if (!await db.BookingParticipants.AnyAsync(p => p.BookingId == booking.BookingId && p.StudentId == owner.StudentId))
            {
                db.BookingParticipants.Add(new BookingParticipant
                {
                    BookingId = booking.BookingId,
                    StudentId = owner.StudentId,
                    Status = ParticipantStatus.Joined,
                    JoinedUtc = DateTime.UtcNow
                });
            }
            await db.SaveChangesAsync(); //One save, so the owner and the member row are stored together.
        }
    }

    /* Adds the SampleMembers rows. Runs after the owners are mapped, because members and senders need Student IDs.
       One save per booking, so each booking gets all of its rows or none. */
    private static async Task SeedSampleMembers(RoomBookingDbContext db, IStudentRepository students, ILogger logger, DateTime nowUtc)
    {
        foreach (var sample in SampleMembers)
        {
            var booking = await db.Bookings.FindAsync(sample.BookingId);
            if (booking == null || booking.OrganiserStudentId == null) continue; //The owner mapping already logged a missing demo account.

            var emails = sample.Members.Concat(sample.Invitees).Concat(sample.Messages.Select(m => m.Sender)).Distinct().ToList();
            var studentIds = new Dictionary<string, int>();
            foreach (var email in emails)
            {
                var student = await students.FindStudentByEmail(email);
                if (student != null) studentIds[email] = student.StudentId;
            }
            if (studentIds.Count < emails.Count)
            {
                logger.LogWarning("[DBInit] Sample booking {BookingId} got no members or messages: a demo account is missing", sample.BookingId);
                continue;
            }

            foreach (var member in sample.Members)
            {
                db.BookingParticipants.Add(new BookingParticipant
                {
                    BookingId = booking.BookingId, StudentId = studentIds[member], Status = ParticipantStatus.Joined, JoinedUtc = nowUtc
                });
            }

            //The plan's invitations are sent before the start and expire at it. Once the booking has started they are left out.
            if (nowUtc < booking.StartUtc)
            {
                foreach (var invitee in sample.Invitees)
                {
                    db.BookingParticipants.Add(new BookingParticipant
                    {
                        BookingId = booking.BookingId, StudentId = studentIds[invitee], Status = ParticipantStatus.Invited, InvitedUtc = nowUtc
                    });
                }
            }

            //Five minutes apart, the last one five minutes before the earlier of now and the start,
            //so no message is in the future or after its booking started.
            var lastSentUtc = (nowUtc < booking.StartUtc ? nowUtc : booking.StartUtc).AddMinutes(-5);
            for (var i = 0; i < sample.Messages.Length; i++)
            {
                db.Messages.Add(new Message
                {
                    BookingId = booking.BookingId,
                    StudentId = studentIds[sample.Messages[i].Sender],
                    Content = sample.Messages[i].Text,
                    SentUtc = lastSentUtc.AddMinutes(-5 * (sample.Messages.Length - 1 - i))
                });
            }

            await db.SaveChangesAsync();
        }
    }
}
