using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RoomBooking.DTOs;
using RoomBooking.Helpers;
using RoomBooking.Models;
using RoomBooking.Service;

namespace RoomBooking.Controllers;

/* The booking page's Chat tab (spec 05, the API contract's Chat section): reading, sending, editing and deleting
   messages. A message belongs to its booking, so every address starts with /api/bookings/{id}/messages, and
   MessageService checks the student's place in that booking before it reads or changes a message, with Subapp 1's
   rules. The student always comes from the token. */
[ApiController]
[Route("api/bookings/{id:int}/messages")]
[Authorize]
public class MessagesController : ApiControllerBase
{
    private readonly IMessageService _messages;
    private readonly ICurrentStudentService _currentStudent;
    private readonly ILogger<MessagesController> _logger;

    public MessagesController(IMessageService messages, ICurrentStudentService currentStudent,
        ILogger<MessagesController> logger)
    {
        _messages = messages;
        _currentStudent = currentStudent;
        _logger = logger;
    }

    /* The chat as the student may see it. GetChat saves a due release first, in the same transaction, so the chat can
       come back already ended. Its access agrees with the booking page's: 404 when the booking is hidden from the
       student, and 403 for a pending invitee or a non-member. */
    [HttpGet]
    public async Task<ActionResult<ChatResponse>> GetChat(int id)
    {
        if (await _currentStudent.GetStudentId(User) is not int studentId)
            return Unauthorized();

        var chat = await _messages.GetChat(id, studentId, DateTime.UtcNow);
        if (!chat.CanRead)
            return ChatRefused(id, chat.Access);
        return new ChatResponse
        {
            Access = chat.Access, // CanWrite, ReadOnlyCheckedOut or ReadOnlyEnded
            Messages = chat.Messages.Select(message => ToChatMessage(message, chat)).ToList()
        };
    }

    /* Send. In one transaction, TrySendMessage checks the student's access, then the text, and saves the message with
       the server time, so a check-out or ending saved at the same moment can't let it in. The answer is the message as
       the chat lists it, found by its sender and that time, so two sends at once each get their own. */
    [HttpPost]
    [ProducesResponseType<ChatMessage>(StatusCodes.Status201Created)]
    public async Task<IActionResult> SendMessage(int id, ChatMessageRequest request)
    {
        if (await _currentStudent.GetStudentId(User) is not int studentId)
            return Unauthorized();

        var nowUtc = DateTime.UtcNow;
        var result = await _messages.TrySendMessage(id, studentId, request.Content, nowUtc);
        if (result != ResultsFromMessage.Sent)
            return MessageRefused(id, result);

        var chat = await _messages.GetChat(id, studentId, nowUtc);
        var sent = chat.Messages.Where(m => m.StudentId == studentId && m.SentUtc == nowUtc).MaxBy(m => m.MessageId);
        if (sent == null)
            return Refused(ResultsFromMessage.MessageNotFound); // Deleted, or its booking cancelled, just after the save
        return Created($"/api/bookings/{id}/messages/{sent.MessageId}", ToChatMessage(sent, chat));
    }

    /* Save on a message's edit form: the same text rules as Send, only on the student's own message and while they
       can write. A message can't be edited to blank: Delete removes it instead. The answer is the edited message as
       the chat lists it. */
    [HttpPut("{messageId:int}")]
    public async Task<ActionResult<ChatMessage>> EditMessage(int id, int messageId, ChatMessageRequest request)
    {
        if (await _currentStudent.GetStudentId(User) is not int studentId)
            return Unauthorized();

        var nowUtc = DateTime.UtcNow;
        var result = await _messages.TryEditMessage(id, messageId, studentId, request.Content, nowUtc);
        if (result != ResultsFromMessage.Edited)
            return MessageRefused(id, result);

        var chat = await _messages.GetChat(id, studentId, nowUtc);
        var edited = chat.Messages.FirstOrDefault(m => m.MessageId == messageId);
        if (edited == null)
            return Refused(ResultsFromMessage.MessageNotFound); // Deleted, or its booking cancelled, just after the save
        return ToChatMessage(edited, chat);
    }

    // Delete message in the dialog: only the student's own message, while they can write. A second delete is 404.
    [HttpDelete("{messageId:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> DeleteMessage(int id, int messageId)
    {
        if (await _currentStudent.GetStudentId(User) is not int studentId)
            return Unauthorized();

        var result = await _messages.TryDeleteMessage(id, messageId, studentId, DateTime.UtcNow);
        if (result == ResultsFromMessage.Deleted)
            return NoContent();
        return MessageRefused(id, result);
    }

    // A chat the student may not read: 404 when the booking is hidden from them, otherwise 403. Logged as in Subapp 1.
    private ObjectResult ChatRefused(int id, ChatAccess access)
    {
        if (access == ChatAccess.Hidden)
        {
            _logger.LogWarning("[MessagesController] Booking not found for the BookingId {BookingId}", id);
            return AccessRefused(BookingAccess.Hidden);
        }
        _logger.LogWarning("[MessagesController] Chat access denied as {Access} for the BookingId {BookingId}", access, id);
        return AccessRefused(BookingAccess.Denied);
    }

    /* A write the service refused. Nothing was saved. Blank or too long text is a field error on content with
       Subapp 1's message, not logged, as in Subapp 1. Anything else logs one line with the result's name. */
    private ObjectResult MessageRefused(int id, ResultsFromMessage result)
    {
        if (result is ResultsFromMessage.Blank or ResultsFromMessage.TooLong)
            return FieldErrors(result, new Dictionary<string, string>
                { ["Content"] = result == ResultsFromMessage.Blank ? MessageValidator.BlankError : MessageValidator.TooLongError });

        _logger.LogWarning("[MessagesController] Chat message refused with the result {Result} for the BookingId {BookingId}", result, id);
        return Refused(result); // CheckedOut and BookingEnded: 409. AccessDenied: 403. BookingNotFound and MessageNotFound: 404
    }

    // A message as the chat lists it. SenderName is null for a deleted account, which the client shows as "Deleted user".
    private static ChatMessage ToChatMessage(Message message, BookingChat chat) => new()
    {
        MessageId = message.MessageId,
        SenderName = message.Student?.Name,
        IsMine = message.StudentId == chat.StudentId,
        Content = message.Content,
        SentUtc = message.SentUtc,
        EditedUtc = message.EditedUtc,
        CanChange = chat.CanChange(message) // Shows Edit and Delete
    };
}
