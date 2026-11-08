using System.Security.Claims;
using Microsoft.AspNetCore.Identity;
using RoomBooking.DAL;
using RoomBooking.Helpers;

namespace RoomBooking.Service;

public class CurrentStudentService : ICurrentStudentService
{
    private readonly UserManager<IdentityUser> _users;
    private readonly IStudentRepository _students;

    public CurrentStudentService(UserManager<IdentityUser> users, IStudentRepository students)
    {
        _users = users;
        _students = students;
    }

    public async Task<int?> GetStudentId(ClaimsPrincipal user)
    {
        var userId = _users.GetUserId(user);
        //TEMPORARY until students can sign in (S03T08, S03T10): visitors see the demo student's bookings, as they do today.
        //Delete this line when the pages require sign-in.
        if (userId == null) return (await _students.FindStudentByEmail(DemoStudent.Email))?.StudentId;
        return (await _students.FindStudentByUserId(userId))?.StudentId;
    }
}
