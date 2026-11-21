using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RoomBooking.Migrations
{
    /// <inheritdoc />
    public partial class AddActivityFields : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ActivityProgramme",
                table: "Bookings",
                type: "TEXT",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CourseCode",
                table: "Bookings",
                type: "TEXT",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Visibility",
                table: "Bookings",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0);

            // Existing bookings stay Private through the default above (D15). Recognised samples get their labels and visibility
            // from the sample-booking table in the student profile review. A new database is still empty here, so DBInit sets them instead.
            // "Group study" is a sample's title in a database created before the samples were renamed.
            void Label(int bookingId, string room, string[] titles, string programme, string courseCode) 
            {
                var titleList = string.Join(", ", titles.Select(title => $"'{title}'"));
                var course = courseCode == null ? "NULL" : $"'{courseCode}'";
                migrationBuilder.Sql($"""
                    UPDATE Bookings SET ActivityProgramme = '{programme}', CourseCode = {course}
                    WHERE BookingId = {bookingId} AND Type = 0 AND Title IN ({titleList})
                      AND RoomId = (SELECT RoomId FROM Rooms WHERE Name = '{room}');
                    """);
            }

            Label(1, "A-204", ["Database revision"], "Bachelor in IT", "IT2100");
            Label(4, "A-206", ["Group study", "Web development practice"], "Bachelor in IT", "IT2200");
            Label(7, "B-101", ["Group study", "Algorithms revision"], "Bachelor in IT", null);
            Label(8, "B-105", ["Group study", "Nursing study group"], "MSc in Nursing", null);
            Label(9, "A-206", ["Group study", "Nursing reading club"], "MSc in Nursing", null);

            // The samples the table marks Public, so Join a room has activities to show.
            void MakePublic(int bookingId, string room, string[] titles)
            {
                var titleList = string.Join(", ", titles.Select(title => $"'{title}'"));
                migrationBuilder.Sql($"""
                    UPDATE Bookings SET Visibility = 1
                    WHERE BookingId = {bookingId} AND Type = 0 AND Title IN ({titleList})
                      AND RoomId = (SELECT RoomId FROM Rooms WHERE Name = '{room}');
                    """);
            }

            MakePublic(7, "B-101", ["Group study", "Algorithms revision"]);
            MakePublic(9, "A-206", ["Group study", "Nursing reading club"]);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ActivityProgramme",
                table: "Bookings");

            migrationBuilder.DropColumn(
                name: "CourseCode",
                table: "Bookings");

            migrationBuilder.DropColumn(
                name: "Visibility",
                table: "Bookings");
        }
    }
}
