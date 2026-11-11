using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using RoomBooking.Models;

namespace RoomBooking.DAL;

// Database context for the RoomBooking application. Inherits from IdentityDbContext<IdentityUser› for user management.
public class RoomBookingDbContext(
    DbContextOptions<RoomBookingDbContext> options) : IdentityDbContext<IdentityUser>(options)
{
    // CRUD operations for Bookings, Rooms, Students, participants and messages are provided through DbSet properties.
    public DbSet<Booking> Bookings => Set<Booking>();
    public DbSet<Room> Rooms => Set<Room>();
    public DbSet<Student> Students => Set<Student>();
    public DbSet<BookingParticipant> BookingParticipants => Set<BookingParticipant>(); //The Student–Booking many-to-many.
    public DbSet<BookingAttendance> BookingAttendances => Set<BookingAttendance>(); // BookingParticipant–BookingAttendance (one-to-many).
    public DbSet<Message> Messages => Set<Message>(); //Booking chat.

    // Configures the model relationships, keys and deletion rules.
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Student>(entity =>
        {
            entity.HasKey(student => student.StudentId); // PK for the Student entity.
            entity.Property(student => student.UserId).IsRequired(); // UserId is required for each Student entity.
            entity.HasIndex(student => student.UserId).IsUnique(); // Ensures that each UserId is unique across Student entities.

            // Configures a one-to-one relationship between Student and IdentityUser
            entity.HasOne(student => student.User)
                .WithOne()
                .HasForeignKey<Student>(student => student.UserId) // Sets UserId in IdentityUser as FK in Student entity.
                .OnDelete(DeleteBehavior.Cascade); // Deleting the IdentityUser also deletes its Student (not the other way round).
        });

        // Deleting a Student never deletes shared history: their links are cleared instead and shown as "Deleted user" (specs 02 and 03).
        modelBuilder.Entity<Booking>(entity =>
        {
            entity.Property(booking => booking.AttendanceRulesApply)
                .HasDefaultValue(true);

            entity.HasOne(booking => booking.OrganiserStudent)
                .WithMany(student => student.OrganisedBookings)
                .HasForeignKey(booking => booking.OrganiserStudentId)
                .OnDelete(DeleteBehavior.SetNull); // Keep the booking, clear its organiser.
        });

        modelBuilder.Entity<BookingParticipant>(entity =>
        {
            entity.HasKey(participant => participant.BookingParticipantId); // Own key, so the row survives when StudentId is cleared.

            // One row per student per booking, so repeated Join/Accept requests cannot add a second membership or take a second seat.
            // SQLite treats NULLs as different values here, so several "Deleted user" rows can stay on the same booking.
            entity.HasIndex(participant => new { participant.BookingId, participant.StudentId }).IsUnique();

            entity.HasOne(participant => participant.Booking)
                .WithMany(booking => booking.BookingParticipants)
                .HasForeignKey(participant => participant.BookingId)
                .OnDelete(DeleteBehavior.Cascade); // Team decision: deleting a booking deletes all its data, including participants and their attendance.

            entity.HasOne(participant => participant.Student)
                .WithMany(student => student.Participations)
                .HasForeignKey(participant => participant.StudentId)
                .OnDelete(DeleteBehavior.SetNull); // Keep membership/attendance history, clear the student.
        });

        modelBuilder.Entity<BookingAttendance>(entity =>
        {
            entity.HasKey(a => a.BookingAttendanceId);  // PK for the BookingAttendance entity.

            entity.HasOne(a => a.BookingParticipant) // Each attendance record belongs to a booking participant.
                .WithMany(p => p.Attendances) // One-to-many relationship: a booking participant can have multiple attendance records.
                .HasForeignKey(a => a.BookingParticipantId)
                .OnDelete(DeleteBehavior.Cascade);

            // Only one attendance record can exist for a booking participant at a time, and it must be the one that is currently active (i.e., not checked out).
            entity.HasIndex(a => a.BookingParticipantId)
                .IsUnique()
                .HasFilter("\"CheckedOutUtc\" IS NULL");  // When `CheckedOutUtc` is null, it means the student has not checked out yet.
        });

        modelBuilder.Entity<Message>(entity =>
        {
            entity.HasOne(message => message.Booking)
                .WithMany(booking => booking.Messages)
                .HasForeignKey(message => message.BookingId)
                .OnDelete(DeleteBehavior.Cascade); // Team decision: deleting a booking deletes its whole chat.

            entity.HasOne(message => message.Student)
                .WithMany(student => student.Messages)
                .HasForeignKey(message => message.StudentId)
                .OnDelete(DeleteBehavior.SetNull); // Keep the message, clear the sender.

            // The chat always loads one booking's messages sorted by time. This index keeps each booking's messages together
            // in time order, so SQLite finds them directly instead of scanning and sorting every message in the app.
            // It works in both directions (oldest or newest first), so the chat layout does not depend on it.
            entity.HasIndex(message => new { message.BookingId, message.SentUtc });
        });
    }
}
