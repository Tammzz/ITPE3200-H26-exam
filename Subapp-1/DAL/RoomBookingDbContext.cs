using Microsoft.EntityFrameworkCore;
using RoomBooking.Models;

namespace RoomBooking.DAL;

public class RoomBookingDbContext : DbContext
{

    public RoomBookingDbContext(DbContextOptions<RoomBookingDbContext> options) : base(options)
    {
       //Empty as we implement rather DbInitSeeding. 
    }
    
    public DbSet<Booking> Bookings { get; set; }
    public DbSet<Room> Rooms { get; set; }

    //public DbSet<Message> Messages { get; set; }


}