using System.ComponentModel.DataAnnotations;

namespace RoomBooking.ViewModels;

// The room filters, shared by Book a room and Join a room (the _RoomFilters partial). Each one is optional.
public class RoomFilterInput
{
    public string? Campus { get; set; }
    public string? Building { get; set; }
    public int? Floor { get; set; }
    [Display(Name = "Minimum seats")]
    public int? MinSeats { get; set; } // "6 or more" is MinSeats = 6.
    public List<string> Equipment { get; set; } = []; // Names from EquipmentOptions; the room must have all of them.
}

// The Book a room search, bound from the query string (GET /Rooms and GET /Rooms/Filters), so every
// search state has its own address. Date and times are campus time (Europe/Oslo).
// RoomsController replaces a missing or unusable date or time with the default before the page is built.
public class RoomSearchInput : RoomFilterInput
{
    public DateOnly? Date { get; set; }
    public TimeOnly? Start { get; set; }
    public TimeOnly? End { get; set; }

    public bool VacantOnly { get; set; } // Desktop switch: show free rooms only.
    public int? RoomId { get; set; } // The room selected on the desktop timeline.
    public int? BookingId { get; set; } // Set while a room is being changed for an existing booking.
    // An opaque create-form snapshot travels separately from the search. Browsing never rewrites it.
    public string? Draft { get; set; }
    public string? DraftReturn { get; set; }
    public int Page { get; set; } = 1; // Desktop page of room columns.
    public string? Month { get; set; } // "yyyy-MM": the month the desktop calendar shows when it is not the chosen date's month. It never changes the search.

    // A copy to build a link from: the link changes one value and keeps the rest of the search.
    public RoomSearchInput Copy()
    {
        var copy = (RoomSearchInput)MemberwiseClone();
        copy.Equipment = [.. Equipment];
        return copy;
    }
}
