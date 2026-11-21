using System.Text.Json;
using System.Text.Json.Serialization;

namespace RoomBooking.Helpers;

/* The API contract's time rule for JSON, both ways:
   - Out: every DateTime is written as UTC ending in Z. SQLite gives dates back without the UTC label, so they are
     labelled here instead of in every DTO.
   - In: a time without the Z is refused, so a campus time sent by mistake can't be saved an hour off. */
public class UtcDateTimeConverter : JsonConverter<DateTime>
{
    public override DateTime Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        if (reader.TokenType != JsonTokenType.String || reader.GetString() is not string text || !text.EndsWith('Z')
            || !reader.TryGetDateTime(out var time))
            throw new JsonException("Send times in UTC, ending in Z, such as 2026-11-20T13:00:00Z.");
        return time; // A value ending in Z is read as UTC.
    }

    public override void Write(Utf8JsonWriter writer, DateTime value, JsonSerializerOptions options) =>
        writer.WriteStringValue(value.Kind == DateTimeKind.Local ? value.ToUniversalTime() : DateTime.SpecifyKind(value, DateTimeKind.Utc));
}
