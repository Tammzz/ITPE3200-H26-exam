namespace RoomBooking.Models;

public class Room
{
    public int RoomId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Building { get; set; } = string.Empty;
    public int Floor { get; set; }
    public int Capacity { get; set; }
    public List<string> Equipment { get; set; } = []; 
    public ICollection<Booking> Bookings { get; set; } = []; //empty list if no bookings available for x room.     
}