using RoomBooking.Models;

namespace RoomBooking.DAL;

/* This interface shares Student data access between invitations and registration.
The creation method returns a status so the service can distinguish a duplicate from a database failure. */
public interface IStudentRepository
{
    Task<Student?> FindStudentByEmail(string email);
    Task<Student?> FindStudentByUserId(string userId);
    /* False means the account already has a profile, including a concurrent duplicate.
    Other database failures reach the registration transaction and trigger a rollback. */
    Task<bool> TryCreateStudent(Student student);
}
