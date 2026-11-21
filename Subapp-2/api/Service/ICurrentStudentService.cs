using System.Security.Claims;
using RoomBooking.Models;

namespace RoomBooking.Service;

//Which student a request belongs to. It comes from the sign-in cookie, never from a form.
public interface ICurrentStudentService
{
    Task<int?> GetStudentId(ClaimsPrincipal user); //Null for a guest, or an account without a Student profile.
    Task<Student?> GetStudent(ClaimsPrincipal user); //The same student with their profile, for pages that show the name.
}
