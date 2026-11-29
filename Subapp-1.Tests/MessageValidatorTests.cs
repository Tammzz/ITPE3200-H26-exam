using RoomBooking.Helpers;

namespace Subapp_1.Tests;

public class MessageValidatorTests
{
    [Fact]
    public void Validate_NonEmptyMessage()
    {
        // Positive: normal chat text passes validation
        Assert.Null(MessageValidator.Validate("Room 204 works for me."));
    }

    [Fact]
    public void Validate_EmptyMessage()
    {
        // Negative: an empty message is refused because it contains no text to send
        Assert.Equal(MessageValidator.BlankError, MessageValidator.Validate(""));
    }

    [Fact]
    public void Validate_MessageExceedsMaxLength()
    {
        // Negative: a message one character over the 500-character limit is refused
        Assert.Equal(
            MessageValidator.TooLongError,
            MessageValidator.Validate(new string('a', MessageValidator.MaxLength + 1)));
    }
}
