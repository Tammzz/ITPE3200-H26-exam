using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using RoomBooking.Models;

namespace RoomBooking.DAL;

// Database context for the RoomBooking application. Inherits from IdentityDbContext<IdentityUser› for user management. 
public class RoomBookingDbContext(
    DbContextOptions<RoomBookingDbContext> options) : IdentityDbContext<IdentityUser>(options) {
    // CRUD operations for Bookings, Rooms, and Students are provided through DbSet properties.
    public DbSet<Booking> Bookings => Set<Booking>();
    public DbSet<Room> Rooms => Set<Room>();
    public DbSet<Student> Students => Set<Student>();

    // Configures the model relationships and constraints for the Student entity.
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Student>(entity =>
        {
            entity.HasKey(student => student.StudentId); // Primary key for the Student entity.
            entity.Property(student => student.UserId).IsRequired(); // UserId is required for each Student entity.
            entity.HasIndex(student => student.UserId).IsUnique(); // Ensures that each UserId is unique across Student entities.

            // Configures a one-to-one relationship between Student and IdentityUser
            entity.HasOne(student => student.User) 
                .WithOne()
                .HasForeignKey<Student>(student => student.UserId) // Sets UserId in IdentityUser as FK in Student entity.
                .OnDelete(DeleteBehavior.Cascade); // Ensures that deleting a Student will also delete the associated IdentityUser.
        });
    }
}