using System.Globalization;
using System.Security.Cryptography;
using System.Text.Json;
using Microsoft.AspNetCore.DataProtection;
using RoomBooking.Models;
using RoomBooking.ViewModels;

namespace RoomBooking.Helpers;

// A self-contained navigation snapshot, not a database record. Raw strings preserve unfinished fields.
// BookingId is set when the snapshot was taken on Edit booking (Change room): it names the booking being
// edited, so the draft only returns to that booking's edit form and never becomes a new booking.
// The activity fields and invitees come last with defaults, so a draft taken before they existed still reads.
public record BookingDraft(string Purpose, string Title, string Description, string RoomId,
    string Date, string Start, string End, string? BookingId = null,
    string Visibility = "", string Programme = "", string Course = "",
    IReadOnlyList<string>? Invitees = null, string InviteeEmail = "")
{
    // True when the draft belongs to the journey the address describes: the same booking id for an edit,
    // and no booking id at all for a new booking.
    public bool IsFor(int? bookingId) =>
        BookingId == bookingId?.ToString(CultureInfo.InvariantCulture);

    // Parsing here does not approve a booking; both booking POSTs still run all validation.
    public BookingFormInput ToInput() => new()
    {
        Title = Title,
        Description = Description,
        RoomId = int.TryParse(RoomId, out var room) ? room : 0,
        Date = DateOnly.TryParseExact(Date, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var date) ? date : null,
        Start = TimeOnly.TryParse(Start, CultureInfo.InvariantCulture, DateTimeStyles.None, out var start) ? start : null,
        End = TimeOnly.TryParse(End, CultureInfo.InvariantCulture, DateTimeStyles.None, out var end) ? end : null,
        // Only the two names count; anything else returns as Private, the form's default.
        Visibility = Visibility == nameof(BookingVisibility.Public) ? BookingVisibility.Public : BookingVisibility.Private,
        ActivityProgramme = string.IsNullOrEmpty(Programme) ? null : Programme,
        CourseCode = string.IsNullOrEmpty(Course) ? null : Course,
        Invitees = Invitees?.ToList() ?? [],
        InviteeEmail = string.IsNullOrEmpty(InviteeEmail) ? null : InviteeEmail
    };
}

// Built-in authenticated encryption and expiry keep drafts independent across tabs, without session storage.
public class BookingDraftProtection
{
    private readonly ITimeLimitedDataProtector _protector;

    public BookingDraftProtection(IDataProtectionProvider provider)
    {
        _protector = provider.CreateProtector("RoomBooking.CreateDraft.v1").ToTimeLimitedDataProtector();
    }

    // Capture starts a two-hour lifetime. Carrying the resulting string through links never renews it.
    public string Protect(BookingDraft draft) => _protector.Protect(JsonSerializer.Serialize(draft), TimeSpan.FromHours(2));

    public BookingDraft? Read(string? payload)
    {
        if (string.IsNullOrWhiteSpace(payload)) return null;
        try
        {
            var draft = JsonSerializer.Deserialize<BookingDraft>(_protector.Unprotect(payload));
            return draft?.Purpose is "change-room" or "edit-time" or "return" ? draft : null;
        }
        catch (Exception exception) when (exception is CryptographicException or JsonException or FormatException)
        {
            // Missing keys, altered payloads and expiry all use the same recovery page, never a blank draft.
            return null;
        }
    }
}
