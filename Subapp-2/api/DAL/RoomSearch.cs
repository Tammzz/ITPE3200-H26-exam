namespace RoomBooking.DAL;

//Criteria for the room filters (mobile Filter rooms, desktop Book a room sidebar and Vacant only).
//Every property is optional; only the ones that are set are applied.
public class RoomSearch
{
    public string? Campus { get; set; }
    public string? Building { get; set; }
    public int? Floor { get; set; }
    public int? MinCapacity { get; set; } //"6 or more" seats means MinCapacity = 6.
    public List<string> Equipment { get; set; } = []; //The room must have ALL of these.
    public DateTime? StartUtc { get; set; }
    public DateTime? EndUtc { get; set; }
    public bool VacantOnly { get; set; } //Needs both StartUtc and EndUtc; removes rooms with a booking that overlaps that time.
}
