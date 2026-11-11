using Microsoft.EntityFrameworkCore.Storage;
using RoomBooking.Models;

namespace RoomBooking.DAL;

//Reads and writes Messages rows. It never decides who may read or write a chat:
//the message service decides that (S06T02) and checks the text with MessageValidator first.
public interface IMessageRepository
{
    Task<IEnumerable<Message>> GetMessagesForBooking(int bookingId);
    Task<Message?> FindMessage(int bookingId, int messageId);
    Task AddMessage(Message message);
    Task EditMessage(Message message, string content, DateTime editedUtc);
    Task DeleteMessage(Message message);
    Task<IDbContextTransaction> StartTransaction();
}
