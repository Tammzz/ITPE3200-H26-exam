using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RoomBooking.Migrations
{
    /// <inheritdoc />
    public partial class RemoveLegacyParticipantAttendance : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CheckedInUtc",
                table: "BookingParticipants");

            migrationBuilder.DropColumn(
                name: "CheckedOutUtc",
                table: "BookingParticipants");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "CheckedInUtc",
                table: "BookingParticipants",
                type: "TEXT",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "CheckedOutUtc",
                table: "BookingParticipants",
                type: "TEXT",
                nullable: true);

            // The legacy schema cannot represent multiple attendances or the automatic-checkout flag.
            migrationBuilder.Sql("""
                UPDATE BookingParticipants
                SET CheckedInUtc = (
                        SELECT CheckedInUtc
                        FROM BookingAttendances
                        WHERE BookingAttendances.BookingParticipantId = BookingParticipants.BookingParticipantId
                        ORDER BY CheckedInUtc DESC, BookingAttendanceId DESC
                        LIMIT 1
                    ),
                    CheckedOutUtc = (
                        SELECT CheckedOutUtc
                        FROM BookingAttendances
                        WHERE BookingAttendances.BookingParticipantId = BookingParticipants.BookingParticipantId
                        ORDER BY CheckedInUtc DESC, BookingAttendanceId DESC
                        LIMIT 1
                    )
                WHERE EXISTS (
                    SELECT 1
                    FROM BookingAttendances
                    WHERE BookingAttendances.BookingParticipantId = BookingParticipants.BookingParticipantId
                );
                """);
        }
    }
}
