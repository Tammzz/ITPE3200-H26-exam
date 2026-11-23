using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace RoomBooking.Helpers;

/* The API contract's rule for times of day in JSON: campus times written "HH:mm", as the dropdowns show them.
   Without it, .NET writes "15:00:00". A request time in any other form is refused, which the API answers with 400. */
public class TimeOfDayConverter : JsonConverter<TimeOnly>
{
    public override TimeOnly Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        if (reader.TokenType != JsonTokenType.String
            || !TimeOnly.TryParseExact(reader.GetString(), "HH:mm", CultureInfo.InvariantCulture, DateTimeStyles.None, out var time))
            throw new JsonException("Send times of day as HH:mm, such as 14:00.");
        return time;
    }

    public override void Write(Utf8JsonWriter writer, TimeOnly value, JsonSerializerOptions options) =>
        writer.WriteStringValue(BookingTimeOptions.Value(value));
}
