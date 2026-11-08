using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RoomBooking.Migrations
{
    /// <inheritdoc />
    public partial class MoveParticipantAttendanceToHistory : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "JoinedUtc",
                table: "BookingParticipants",
                type: "TEXT",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "BookingAttendances",
                columns: table => new
                {
                    BookingAttendanceId = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    BookingParticipantId = table.Column<int>(type: "INTEGER", nullable: false),
                    CheckedInUtc = table.Column<DateTime>(type: "TEXT", nullable: false),
                    CheckedOutUtc = table.Column<DateTime>(type: "TEXT", nullable: true),
                    CheckedOutAutomatically = table.Column<bool>(type: "INTEGER", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BookingAttendances", x => x.BookingAttendanceId);
                    table.ForeignKey(
                        name: "FK_BookingAttendances_BookingParticipants_BookingParticipantId",
                        column: x => x.BookingParticipantId,
                        principalTable: "BookingParticipants",
                        principalColumn: "BookingParticipantId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.Sql("""
                INSERT INTO BookingAttendances
                    (BookingParticipantId, CheckedInUtc, CheckedOutUtc, CheckedOutAutomatically)
                SELECT BookingParticipantId, CheckedInUtc, CheckedOutUtc, NULL
                FROM BookingParticipants
                WHERE CheckedInUtc IS NOT NULL;
                """);

            migrationBuilder.Sql("""
                UPDATE BookingParticipants
                SET Status = 2
                WHERE Status = 1 AND CheckedOutUtc IS NOT NULL;
                """);

            migrationBuilder.CreateIndex(
                name: "IX_BookingAttendances_BookingParticipantId",
                table: "BookingAttendances",
                column: "BookingParticipantId",
                unique: true,
                filter: "\"CheckedOutUtc\" IS NULL");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // The old schema can store only one attendance per participant; the preceding migration restores the latest one.
            migrationBuilder.Sql("""
                UPDATE BookingParticipants
                SET Status = 1
                WHERE Status = 2;
                """);

            migrationBuilder.DropTable(
                name: "BookingAttendances");

            migrationBuilder.DropColumn(
                name: "JoinedUtc",
                table: "BookingParticipants");
        }
    }
}
