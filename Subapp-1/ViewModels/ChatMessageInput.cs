using System.ComponentModel.DataAnnotations;
using RoomBooking.Helpers;

namespace RoomBooking.ViewModels;

/* The text posted by the chat composer and by the edit form. Only the text comes from the form: the booking and
   message come from the address, and the sender and times from the server.
   [Required] refuses empty text and text of only spaces or line breaks. The length is checked with
   MessageValidator instead of [StringLength], because a browser posts each line break as two characters
   but counts it as one for maxlength. The message service checks the text again before saving. */
public class ChatMessageInput : IValidatableObject
{
    // The form field is "Message.Content". A fixed prefix means other posted names can't change how the text is bound.
    public const string Prefix = "Message";
    public const string FieldName = Prefix + "." + nameof(Content);

    [Required(ErrorMessage = MessageValidator.BlankError)]
    public string? Content { get; set; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (MessageValidator.Validate(Content) is string error)
            yield return new ValidationResult(error, [nameof(Content)]);
    }
}
