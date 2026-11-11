namespace RoomBooking.Helpers;

//The D14 rules for chat message text, shared by the message service (S06T02) and the chat input model (S06T03).
//Runs without saving anything, so sending and editing use the same check.
public static class MessageValidator
{
    public const int MaxLength = 500;
    public const string BlankError = "Write a message before sending.";
    public const string TooLongError = "Use 500 characters or fewer."; //Keep the number in step with MaxLength.

    //Turns each \r\n into \n, then removes spaces and line breaks at the start and end.
    //A browser posts every line break as \r\n but counts it as one character for maxlength, so it counts as one here too.
    //The rest is kept as typed, and Razor encodes it on display (D14).
    public static string Normalise(string? content) => content?.Replace("\r\n", "\n").Trim() ?? string.Empty;

    //The error to show under the composer, or null when the message may be saved.
    //Checks the trimmed text, so a message of only spaces or line breaks is blank.
    //Length counts UTF-16 code units, the same as the browser's maxlength: a line break counts as one and most emoji as two (D14).
    public static string? Validate(string? content)
    {
        var text = Normalise(content);
        if (text.Length == 0) return BlankError;
        if (text.Length > MaxLength) return TooLongError;
        return null;
    }
}
