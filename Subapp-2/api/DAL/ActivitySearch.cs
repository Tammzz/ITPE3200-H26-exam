namespace RoomBooking.DAL;

//What Join a room asks for. Every property is optional; only the ones that are set are applied.
public class ActivitySearch
{
    public DateTime? StartUtc { get; set; } //The window, in UTC. The controller converts campus time (spec 05).
    public DateTime? EndUtc { get; set; }
    public string? Campus { get; set; }
    public string? Building { get; set; }
    public int? Floor { get; set; }
    public int? MinCapacity { get; set; }
    public List<string> Equipment { get; set; } = [];
    public string? Programme { get; set; } //Set: only activities with this programme. Null ("Any"): unlabelled ones too.
    public string? CourseCode { get; set; }

    //The room part, for RoomFilter. Vacant only stays on room search (spec 05).
    public RoomSearch ToRoomSearch() => new() { Campus = Campus, Building = Building, Floor = Floor, MinCapacity = MinCapacity, Equipment = Equipment };
}
