using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace RoomBooking.Models;

public class Student {
    public int StudentId { get; set; }

    [Required]
    public string UserId { get; set; } = string.Empty;

    public IdentityUser User { get; set; } = default!;

    [Required]
    public string Name { get; set; } = string.Empty;

    [Required]
    public string Programme { get; set; } = string.Empty;

    public int? GraduationYear { get; set; }

    public ICollection<BookingParticipant> Participations { get; set; } = []; //Bookings the student has joined or been invited to.
    public ICollection<Message> Messages { get; set; } = []; //Messages the student has sent.
    public ICollection<Booking> OrganisedBookings { get; set; } = []; //Bookings the student organises.
}