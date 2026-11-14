using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace RoomBooking.Service;

public class BookingReleaseBackgroundService : BackgroundService
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<BookingReleaseBackgroundService> _logger;

    public BookingReleaseBackgroundService(IServiceScopeFactory scopeFactory,
        ILogger<BookingReleaseBackgroundService> logger)
    {
        _scopeFactory = scopeFactory;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        using var timer = new PeriodicTimer(TimeSpan.FromSeconds(30));
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await using var scope = _scopeFactory.CreateAsyncScope();
                var attendanceService = scope.ServiceProvider.GetRequiredService<IAttendanceService>();
                await attendanceService.ProcessDueRelease(DateTime.UtcNow);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Booking release check failed.");
            }

            await timer.WaitForNextTickAsync(stoppingToken);
        }
    }
}
