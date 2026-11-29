using RoomBooking.Helpers;

namespace Subapp_1.Tests;

public class BookingTimeValidatorTests
{
    private static readonly DateTime Now = new(2026, 11, 29, 12, 0, 0);

    [Fact]
    public void Validate_Positive_FutureBooking()
    {
        // Arrange: Set up the test data
        var bookingDate = new DateOnly(2026, 11, 30); // Booking date
        var startTime = new TimeOnly(9, 0); // Start time
        var endTime = new TimeOnly(10, 0); // End time

        // Act: Execute the booking time validation
        var errors = BookingTimeValidator.Validate(
            bookingDate, startTime, endTime, Now);

        // Assert: Verify that no validation errors are returned
        Assert.Empty(errors);
    }

    [Fact]
    public void Validate_Negative_InvalidBooking()
    {
        // Arrange: Set up test data with an end time equal to the start time
        var bookingDate = new DateOnly(2026, 11, 30); // Booking date
        var startTime = new TimeOnly(10, 0); // Start time
        var endTime = new TimeOnly(10, 0); // End time

        // Act: Execute the booking time validation
        var errors = BookingTimeValidator.Validate(
            bookingDate, startTime, endTime, Now);

        // Assert: Check that the validation errors contain the expected rule for end time not being after start time
        Assert.Contains(errors, error => error.Rule == BookingTimeRule.EndNotAfterStart);
    }

}
