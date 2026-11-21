using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using RoomBooking.Models;

namespace RoomBooking.DAL;

public class MessageRepository : IMessageRepository
{
    private readonly RoomBookingDbContext _db;
    private readonly ILogger<MessageRepository> _logger;

    public MessageRepository(RoomBookingDbContext db, ILogger<MessageRepository> logger)
    {
        _db = db;
        _logger = logger;
    }

    //Starts the transaction for one chat operation: the membership and ending checks and the message save (spec 06).
    //Every repository shares the same DbContext in a request, so this also covers participant and booking reads and writes.
    //Start only one per request: a second StartTransaction while one is open fails.
    public Task<IDbContextTransaction> StartTransaction() => _db.Database.BeginTransactionAsync();

    //One booking's chat, oldest first, with each sender for the name. A null Student is a deleted user, shown as "Deleted user".
    //Messages sent at the same time go by the lowest MessageId, so the order is the same on every load (spec 06).
    public async Task<IEnumerable<Message>> GetMessagesForBooking(int bookingId)
    {
        try
        {
            return await _db.Messages.AsNoTracking()
                .Include(m => m.Student)
                .Where(m => m.BookingId == bookingId)
                .OrderBy(m => m.SentUtc)
                .ThenBy(m => m.MessageId)
                .ToListAsync();
        }
        catch (Exception e)
        {
            _logger.LogError("[MessageRepository] ToListAsync() failed in GetMessagesForBooking() for the BookingId {BookingId}, error message: {ErrorMessage}", bookingId, e.Message);
            throw;
        }
    }

    //One message, or null. It must belong to this booking, so a message ID from another chat is not found (spec 06).
    //Tracked, so the service can edit or delete this same row after checking the author.
    public async Task<Message?> FindMessage(int bookingId, int messageId)
    {
        try
        {
            return await _db.Messages
                .FirstOrDefaultAsync(m => m.MessageId == messageId && m.BookingId == bookingId);
        }
        catch (Exception e)
        {
            _logger.LogError("[MessageRepository] FirstOrDefaultAsync() failed in FindMessage() for the BookingId {BookingId} and MessageId {MessageId}, error message: {ErrorMessage}", bookingId, messageId, e.Message);
            throw;
        }
    }

    //Saves a new message. The service sets the booking, the sender, the trimmed text and SentUtc from the server time.
    public async Task AddMessage(Message message)
    {
        try
        {
            _db.Messages.Add(message);
            await _db.SaveChangesAsync();
        }
        catch (Exception e)
        {
            _logger.LogError("[MessageRepository] AddMessage() failed for the BookingId {BookingId} and StudentId {StudentId}, error message: {ErrorMessage}", message.BookingId, message.StudentId, e.Message);
            throw;
        }
    }

    //Replaces the text and records when it was edited. Takes the tracked row from FindMessage and text the service has already checked.
    public async Task EditMessage(Message message, string content, DateTime editedUtc)
    {
        try
        {
            message.Content = content;
            message.EditedUtc = editedUtc;
            await _db.SaveChangesAsync();
        }
        catch (Exception e)
        {
            _logger.LogError("[MessageRepository] EditMessage() failed for the MessageId {MessageId}, error message: {ErrorMessage}", message.MessageId, e.Message);
            throw;
        }
    }

    //Removes a message for everyone. Takes the tracked row from FindMessage.
    public async Task DeleteMessage(Message message)
    {
        try
        {
            _db.Messages.Remove(message);
            await _db.SaveChangesAsync();
        }
        catch (Exception e)
        {
            _logger.LogError("[MessageRepository] DeleteMessage() failed for the MessageId {MessageId}, error message: {ErrorMessage}", message.MessageId, e.Message);
            throw;
        }
    }
}
