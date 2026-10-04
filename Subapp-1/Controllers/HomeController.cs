using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using RoomBooking.DAL;
using RoomBooking.Helpers;
using RoomBooking.Models;
using RoomBooking.ViewModels;

namespace RoomBooking.Controllers;

public class HomeController : Controller
{
    private readonly IBookingRepository _bookingRepository;
    private readonly ILogger<HomeController> _logger; // For the QA & Reliability owner's log calls (spec 03, Error hand-off).

    public HomeController(IBookingRepository bookingRepository, ILogger<HomeController> logger)
    {
        _bookingRepository = bookingRepository;
        _logger = logger;
    }

    // Dashboard (screens 00 and 00b): the demo student's next booking and the number of upcoming ones.
    public async Task<IActionResult> Index()
    {
        // GetBookings returns Upcoming soonest first (ordered by StartUtc), so the first one is the next booking.
        var upcoming = (await _bookingRepository.GetBookings(new BookingListQuery
        {
            Organiser = DemoStudent.Name,
            Tab = BookingTab.Upcoming
        })).ToList();

        var next = upcoming.FirstOrDefault();

        // The Bookings controller arrives in a later build step, so the details address is written out here for now.
        // The card title is an h3, under the page's "Next booking" h2.
        var nextCard = next == null
            ? null
            : BookingDisplay.ToCard(next, Url.Content($"~/Bookings/Details/{next.BookingId}"), headingLevel: 3);

        return View(new DashboardViewModel(DemoStudent.Name, nextCard, upcoming.Count));
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
