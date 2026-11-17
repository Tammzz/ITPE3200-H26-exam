namespace RoomBooking.Helpers;

//"Try again" on the Something went wrong page (spec 03, Error hand-off): the page the student came from,
//taken from the Referer header. The header comes from the browser, so it is only used when it names a page
//on this site that can be opened with a link. Anything else gives the fallback (My bookings).
public static class ReturnAddress
{
    //The error pages themselves: a link back to one of them would only show the error again.
    private static readonly string[] ErrorPages = ["/Home/Error", "/Home/StatusPage"];

    //Pages that only answer a form post, so a link (a GET) cannot open them: Check your booking is the answer
    //to POST /Bookings/Review, Invitees is the answer to Add and Remove under Invite students, and Navigate only
    //redirects. Add a new POST-only action here.
    private static readonly string[] PostOnlyPages = ["/Bookings/Review", "/Bookings/Invitees", "/Bookings/Navigate"];

    //referrer: the Referer header as sent. scheme and host: the current request's (Request.Scheme and
    //Request.Host.Value, the host with its port). Returns the referrer's path and query, or the fallback.
    public static string FromReferrer(string? referrer, string scheme, string host, string fallback)
    {
        if (!Uri.TryCreate(referrer, UriKind.Absolute, out var page)) return fallback;

        //Same site only: the scheme, host and port must be the current request's.
        var sameSite = string.Equals(page.Scheme, scheme, StringComparison.OrdinalIgnoreCase)
            && string.Equals(page.Authority, host, StringComparison.OrdinalIgnoreCase);
        if (!sameSite) return fallback;

        //Only the path and query are kept, so the link can never leave the site. A path that starts with two
        //slashes (or a slash and a backslash) would be read by the browser as another host.
        var address = page.PathAndQuery;
        if (!address.StartsWith('/') || address.StartsWith("//") || address.StartsWith("/\\")) return fallback;

        var path = page.AbsolutePath.TrimEnd('/');
        if (ErrorPages.Concat(PostOnlyPages).Any(p => path.Equals(p, StringComparison.OrdinalIgnoreCase))) return fallback;

        //Add booking details shown again after an error or a clash is the answer to a form post at
        //"/Bookings/Create" with no query. The form itself always has its room in the query.
        if (path.Equals("/Bookings/Create", StringComparison.OrdinalIgnoreCase) && page.Query.Length <= 1) return fallback;

        return address;
    }
}
