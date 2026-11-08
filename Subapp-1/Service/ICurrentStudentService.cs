using System.Security.Claims;

namespace RoomBooking.Service;

//Which student a request belongs to. It comes from the sign-in cookie, never from a form.
public interface ICurrentStudentService
{
    Task<int?> GetStudentId(ClaimsPrincipal user); //Null when no student is found.
}
