namespace RoomBooking.DTOs;

// GET /api/options/profile: the lists the registration and profile forms offer.
public class ProfileOptionsResponse
{
    public required IReadOnlyList<OptionItem> Programmes { get; set; }
    public required IReadOnlyList<int> GraduationYears { get; set; }
}

// One choice in a list. The form shows Label and sends Value.
public class OptionItem
{
    public required string Value { get; set; }
    public required string Label { get; set; }
}
