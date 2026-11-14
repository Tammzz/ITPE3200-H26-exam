using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RoomBooking.Migrations
{
    /// <inheritdoc />
    public partial class AddAttendanceEndingFields : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "AttendanceRulesApply",
                table: "Bookings",
                type: "INTEGER",
                nullable: false,
                defaultValue: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "EarlyEndedUtc",
                table: "Bookings",
                type: "TEXT",
                nullable: true);

            migrationBuilder.Sql("""
                UPDATE Bookings
                SET AttendanceRulesApply = 0
                WHERE julianday(EndUtc) <= julianday('now');
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AttendanceRulesApply",
                table: "Bookings");

            migrationBuilder.DropColumn(
                name: "EarlyEndedUtc",
                table: "Bookings");
        }
    }
}
