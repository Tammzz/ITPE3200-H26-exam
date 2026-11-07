using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using RoomBooking.Models;

namespace RoomBooking.DAL;

public class StudentRepository : IStudentRepository
{
    private readonly RoomBookingDbContext _db;
    private readonly ILookupNormalizer _normalizer;
    private readonly ILogger<StudentRepository> _logger;

    public StudentRepository(RoomBookingDbContext db, ILookupNormalizer normalizer, ILogger<StudentRepository> logger)
    {
        _db = db;
        _normalizer = normalizer;
        _logger = logger;
    }

    //The student with this account email, or null. Used to find the student an organiser invites.
    //Compares Identity's normalised email, as Identity's own email lookup does, so "Miya@Example.com" matches "miya@example.com".
    public async Task<Student?> FindStudentByEmail(string email)
    {
        try
        {
            var normalizedEmail = _normalizer.NormalizeEmail(email.Trim());
            return await _db.Students.AsNoTracking()
                .FirstOrDefaultAsync(s => s.User.NormalizedEmail == normalizedEmail);
        }
        catch (Exception e)
        {
            _logger.LogError("[StudentRepository] FirstOrDefaultAsync() failed in FindStudentByEmail(), error message: {ErrorMessage}", e.Message);
            throw;
        }
    }
}
