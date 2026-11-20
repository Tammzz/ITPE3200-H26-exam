namespace RoomBooking.Models;

public class Room
{
    public int RoomId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Campus { get; set; } = string.Empty; //For instance "Willow Campus". Used by the Campus filter and shown on room and booking details.
    public string Building { get; set; } = string.Empty;
    public int Floor { get; set; }
    public int Capacity { get; set; }
    public List<string> Equipment { get; set; } = []; //Values come from Helpers/EquipmentOptions so filters and sample data use the same names.
    public ICollection<Booking> Bookings { get; set; } = []; //empty list if no bookings available for x room.     
}