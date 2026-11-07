using RoomBooking.Models;

namespace RoomBooking.DAL;

//Reads Student rows. Started for invitations (spec 05). Finding the signed-in student and
//profile reads and updates (spec 03) can add their methods here.
public interface IStudentRepository
{
    Task<Student?> FindStudentByEmail(string email);
}
