namespace RoomBooking.DTOs;

/* POST /api/account/register. Every field may be missing or empty: AccountService checks them all with Subapp 1's
messages, so none is marked required here. */
public class RegisterRequest
{
    public string? Name { get; set; }
    public string? Email { get; set; }
    public string? Password { get; set; }
    public string? Programme { get; set; }
    public int? GraduationYear { get; set; }
}

// POST /api/account/login. The controller checks the fields with Subapp 1's messages before signing in.
public class LoginRequest
{
    public string? Email { get; set; }
    public string? Password { get; set; }
}

// The sign-in response, from registration and sign-in. The client sends Token as "Authorization: Bearer <token>".
public class SignInResponse
{
    public required string Token { get; set; }
    public required DateTime ExpiresUtc { get; set; }
}
