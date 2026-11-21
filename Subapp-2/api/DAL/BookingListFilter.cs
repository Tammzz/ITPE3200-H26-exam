using Microsoft.EntityFrameworkCore;
using RoomBooking.Models;

namespace RoomBooking.DAL;

//The search and date range shared by every My bookings list, so the tabs cannot drift apart (D10).
public static class BookingListFilter
{
    public static IQueryable<Booking> Apply(IQueryable<Booking> bookings, string? search, DateTime? fromUtc, DateTime? toUtc)
    {
        if (!string.IsNullOrWhiteSpace(search))
        {
            var pattern = "%" + EscapeLike(search.Trim()) + "%"; //SQLite LIKE ignores case for A–Z only (not æ, ø, å).
            bookings = bookings.Where(b => EF.Functions.Like(b.Title, pattern, "\\") || EF.Functions.Like(b.Room.Name, pattern, "\\")
                || EF.Functions.Like(b.CourseCode, pattern, "\\")); //Matches what the card shows (D10).
        }

        if (fromUtc is DateTime from && toUtc is DateTime to)
        {
            bookings = bookings.Where(b => b.StartUtc < to && (b.EarlyEndedUtc ?? b.EndUtc) > from); // Bookings that overlap the chosen range.
        }

        return bookings;
    }

    private static string EscapeLike(string text) => //So a search for "50%" or "a_b" is matched literally.
        text.Replace("\\", "\\\\").Replace("%", "\\%").Replace("_", "\\_");
}
