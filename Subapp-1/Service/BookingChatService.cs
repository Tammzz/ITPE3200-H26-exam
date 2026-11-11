using Microsoft.EntityFrameworkCore;
using RoomBooking.DAL;
using RoomBooking.Models;

namespace RoomBooking.Service;

public sealed class BookingChatService : IBookingChatService
{
    private readonly RoomBookingDbContext _db;
    private readonly IEndingService _ending;

    public BookingChatService(RoomBookingDbContext db, IEndingService ending)
    {
        _db = db;
        _ending = ending;
    }

    public async Task<BookingChatReadResult> GetMessages(
        int bookingId, int studentId, DateTime nowUtc)
    {
        await _ending.ProcessDueReleases(nowUtc);

        var booking = await _db.Bookings.AsNoTracking()
            .SingleOrDefaultAsync(b => b.BookingId == bookingId);
        if (booking is null || booking.Type != BookingType.StudentBooking)
            return new(BookingChatResult.BookingNotFound, []);

        var participant = await _db.BookingParticipants.AsNoTracking()
            .SingleOrDefaultAsync(p => p.BookingId == bookingId && p.StudentId == studentId);
        if (booking.Visibility != BookingVisibility.Public &&
            participant is null && booking.OrganiserStudentId != studentId)
            return new(BookingChatResult.BookingNotFound, []);

        if (participant?.Status is not (ParticipantStatus.Joined or ParticipantStatus.CheckedOut))
            return new(BookingChatResult.AccessDenied, []);

        var messages = await _db.Messages.AsNoTracking()
            .Include(m => m.Student)
            .Where(m => m.BookingId == bookingId)
            .OrderBy(m => m.SentUtc)
            .ThenBy(m => m.MessageId)
            .ToListAsync();
        return new(BookingChatResult.Success, messages);
    }

    public async Task<BookingChatResult> TrySendMessage(
        int bookingId, int studentId, string content, DateTime nowUtc)
    {
        if (string.IsNullOrWhiteSpace(content))
            return BookingChatResult.InvalidMessage;

        await using var transaction = await _db.Database.BeginTransactionAsync();
        await _ending.ProcessDueReleasesInTransaction(nowUtc);

        var booking = await _db.Bookings
            .SingleOrDefaultAsync(b => b.BookingId == bookingId);
        if (booking is null || booking.Type != BookingType.StudentBooking)
            return BookingChatResult.BookingNotFound;

        var participant = await _db.BookingParticipants
            .SingleOrDefaultAsync(p => p.BookingId == bookingId && p.StudentId == studentId);
        if (booking.Visibility != BookingVisibility.Public &&
            participant is null && booking.OrganiserStudentId != studentId)
            return BookingChatResult.BookingNotFound;

        if (!await _ending.EnsureActiveInTransaction(bookingId, nowUtc))
        {
            await transaction.CommitAsync();
            return BookingChatResult.BookingClosed;
        }

        if (participant?.Status == ParticipantStatus.CheckedOut)
            return BookingChatResult.ReadOnly;
        if (participant?.Status != ParticipantStatus.Joined)
            return BookingChatResult.AccessDenied;

        _db.Messages.Add(new Message
        {
            BookingId = bookingId,
            StudentId = studentId,
            Content = content,
            SentUtc = nowUtc
        });
        await _db.SaveChangesAsync();
        await transaction.CommitAsync();
        return BookingChatResult.Success;
    }
}
