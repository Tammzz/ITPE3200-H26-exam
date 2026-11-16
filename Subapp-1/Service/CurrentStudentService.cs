using System.Security.Claims;
using Microsoft.AspNetCore.Identity;
using RoomBooking.DAL;
using RoomBooking.Models;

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

    public async Task<int?> GetStudentId(ClaimsPrincipal user) => (await GetStudent(user))?.StudentId;

    //Guests have no account ID, so they get no student. Pages that need a student require sign-in.
    public async Task<Student?> GetStudent(ClaimsPrincipal user)
    {
        var userId = _users.GetUserId(user);
        return userId == null ? null : await _students.FindStudentByUserId(userId);
    }
}
