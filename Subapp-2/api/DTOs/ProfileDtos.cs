namespace RoomBooking.DTOs;

// GET /api/me/profile, and the answer to PUT /api/me/profile. GraduationYear is always sent, and may be null.
public class ProfileResponse
{
    public required string Name { get; set; }
    public required string Email { get; set; }
    public required string Programme { get; set; }
    public required int? GraduationYear { get; set; }
}

// PUT /api/me/profile. StudentProfileService checks every field with Subapp 1's messages, so none is marked required.
public class ProfileUpdateRequest
{
    public string? Name { get; set; }
    public string? Programme { get; set; }
    public int? GraduationYear { get; set; }
}

// PUT /api/me/password. AccountService checks both fields with Subapp 1's messages.
public class PasswordChangeRequest
{
    public string? CurrentPassword { get; set; }
    public string? NewPassword { get; set; }
}
