using Microsoft.AspNetCore.Identity;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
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

    /* The student with this account email, or null. Used to find the student an organiser invites.
    Compares Identity's normalised email, as Identity's own email lookup does, so "Miya@Example.com" matches "miya@example.com". */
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

    /* Student suggestions under Invite students (D21). Compares Identity's normalised emails, as FindStudentByEmail does,
    so letter case does not matter. StartsWith treats % and _ in the typed text as ordinary characters.
    Only the name and email are selected, so the rest of the account, such as the password hash, is never loaded. */
    public async Task<IReadOnlyList<StudentSuggestion>> FindStudentsByEmailStart(string emailStart,
        IReadOnlyCollection<int> excludedStudentIds, IReadOnlyCollection<string> excludedEmails, int limit)
    {
        try
        {
            var normalizedStart = _normalizer.NormalizeEmail(emailStart.Trim()) ?? "";
            if (normalizedStart.Length == 0) return []; //An empty start would match every student.
            var normalizedExcluded = excludedEmails.Select(e => _normalizer.NormalizeEmail(e.Trim())).OfType<string>().ToList();

            return await _db.Students.AsNoTracking()
                .Where(s => s.User.NormalizedEmail != null && s.User.NormalizedEmail.StartsWith(normalizedStart))
                .Where(s => !excludedStudentIds.Contains(s.StudentId) && !normalizedExcluded.Contains(s.User.NormalizedEmail!))
                .OrderBy(s => s.User.NormalizedEmail)
                .Take(limit)
                .Select(s => new StudentSuggestion(s.Name, s.User.Email!))
                .ToListAsync();
        }
        catch (Exception e)
        {
            //The typed text stays out of the log.
            _logger.LogError("[StudentRepository] ToListAsync() failed in FindStudentsByEmailStart(), error message: {ErrorMessage}", e.Message);
            throw;
        }
    }

    /* The UserId link identifies the profile owned by the signed-in Identity account.
    AsNoTracking keeps this read separate from the new entity that registration may save. */
    public async Task<Student?> FindStudentByUserId(string userId)
    {
        try
        {
            return await _db.Students.AsNoTracking()
                .FirstOrDefaultAsync(student => student.UserId == userId);
        }
        catch (Exception exception)
        {
            _logger.LogError("[StudentRepository] FindStudentByUserId() failed: {ErrorMessage}", exception.Message);
            throw;
        }
    }

    public async Task<bool> TryCreateStudent(Student student)
    {
        try
        {
            // The tracked-row check stops this request attaching a second profile before EF sends an insert.
            if (_db.Students.Local.Any(existing => existing.UserId == student.UserId))
                return false;

            _db.Students.Add(student);
            await _db.SaveChangesAsync();
            return true;
        }
        catch (DbUpdateException exception) when
            (exception.InnerException is SqliteException { SqliteExtendedErrorCode: 2067 } &&
             exception.Entries.Any(entry => ReferenceEquals(entry.Entity, student))) // This insert hit the unique UserId constraint.
        {
            /* Two requests can pass the earlier lookup, so the unique UserId index provides the final check.
            Detaching only this failed insert leaves the caller's other tracked work available to roll back. */
            _db.Entry(student).State = EntityState.Detached;
            if (await _db.Students.AsNoTracking().AnyAsync(existing => existing.UserId == student.UserId))
                return false;

            _logger.LogError("[StudentRepository] TryCreateStudent() failed: {ErrorMessage}", exception.Message);
            throw;
        }
        catch (Exception exception)
        {
            _logger.LogError("[StudentRepository] TryCreateStudent() failed: {ErrorMessage}", exception.Message);
            throw;
        }
    }

    public Task<IDbContextTransaction> StartTransaction() => _db.Database.BeginTransactionAsync();

    public async Task<bool> UpdateStudentProfile(string userId, string name, string programme, int? graduationYear)
    {
        try
        {
            // Tracked, so only the three editable fields change. The account link and StudentId stay as saved.
            var student = await _db.Students.FirstOrDefaultAsync(existing => existing.UserId == userId);
            if (student == null) return false;

            student.Name = name;
            student.Programme = programme;
            student.GraduationYear = graduationYear;
            await _db.SaveChangesAsync();
            return true;
        }
        catch (Exception exception)
        {
            _logger.LogError("[StudentRepository] UpdateStudentProfile() failed: {ErrorMessage}", exception.Message);
            throw;
        }
    }

    /* Account deletion (S03T09): deletes the Student profile. The database clears this student from bookings, participant rows
    and messages (SetNull), so shared history stays as Deleted user. The profile service deletes the Identity account straight after,
    in the same transaction. False means the account has no Student profile. */
    public async Task<bool> DeleteStudent(int studentId)
    {
        try
        {
            var student = await _db.Students.FirstOrDefaultAsync(s => s.StudentId == studentId); // Tracked, so it can be removed.
            if (student == null) return false;

            _db.Students.Remove(student);
            await _db.SaveChangesAsync();
            return true;
        }
        catch (Exception exception)
        {
            _logger.LogError("[StudentRepository] DeleteStudent() failed for the StudentId {StudentId}: {ErrorMessage}", studentId, exception.Message);
            throw;
        }
    }
}
