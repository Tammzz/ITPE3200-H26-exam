using Microsoft.EntityFrameworkCore.Storage;
using NSubstitute;
using RoomBooking.DAL;
using RoomBooking.Models;
using RoomBooking.Service;

namespace Subapp_1.Tests;

public class BookingServiceTests
{
    private static readonly DateTime Now = new(2026, 11, 29, 8, 0, 0, DateTimeKind.Utc);

    [Fact]
    public async Task TryCreateBooking_Positive_SavesBooking()
    {
        // Arrange
        // Create the test fixture with the required mocked dependencies
        var fixture = CreateFixture();

        // Configure the room repository to return an available room with a capacity of 4 participants
        var availableRoom = new Room
        {
            RoomId = 1,
            Capacity = 4
        };

        fixture.Rooms.GetRoomWithBookings(
                Arg.Any<int>(),
                Arg.Any<DateTime>(),
                Arg.Any<DateTime>())
            .Returns(Task.FromResult<Room?>(availableRoom));

        // Create a new booking to be submitted
        var booking = NewBooking();

        // Act: Attempt to create the booking
        var result = await fixture.Service.TryCreateBooking(booking, Now);

        // Assert
        Assert.Equal(ResultsFromBooking.Success, result); // Verify that the booking operation was successful

        await fixture.Bookings.Received(1).Create(booking); // Verify that the booking was saved exactly once

        await fixture.Transaction.Received(1) // Verify that the database transaction was committed exactly once
            .CommitAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task TryCreateBooking_Negative_ReturnsClashWithoutSaving()
    {
        // Arrange
        // Create the test fixture with the required mocked dependencies
        var fixture = CreateFixture();

        // Create an existing booking from 09:00 to 11:00
        var existingBooking = new Booking
        {
            BookingId = 10,
            RoomId = 1,
            StartUtc = new DateTime(2026, 11, 30, 9, 0, 0),
            EndUtc = new DateTime(2026, 11, 30, 11, 0, 0)
        };

        // Configure the room repository to return a room that already has the existing booking
        var roomWithBooking = new Room
        {
            RoomId = 1,
            Capacity = 4,
            Bookings = [existingBooking]
        };

        fixture.Rooms.GetRoomWithBookings(
                Arg.Any<int>(),
                Arg.Any<DateTime>(),
                Arg.Any<DateTime>())
            .Returns(Task.FromResult<Room?>(roomWithBooking));

        // Create a new booking from 10:00 to 12:00. This overlaps with the existing booking
        var newBooking = new Booking
        {
            RoomId = 1,
            StartUtc = new DateTime(2026, 11, 30, 10, 0, 0),
            EndUtc = new DateTime(2026, 11, 30, 12, 0, 0)
        };

        // Act
        // Attempt to create the new booking
        var result = await fixture.Service.TryCreateBooking(newBooking, Now);

        // Assert
        // Verify that the operation returns Clash
        Assert.Equal(ResultsFromBooking.Clash, result);

        // Verify that no new booking was saved
        await fixture.Bookings.DidNotReceive()
            .Create(Arg.Any<Booking>());
    }

    // Current organiser can cancel a student booking before it starts
    [Fact]
    public async Task TryCancelBooking_Positive_DeletesBooking()
    {
        // Arrange
        // Create the test fixture with the required mocked dependencies
        var fixture = CreateFixture();

        // Create an existing booking with booking ID 7 and assign student ID 12 as its organiser
        var booking = NewBooking();
        booking.BookingId = 7;
        booking.OrganiserStudentId = 12;

        // Configure the booking repository to return the existing booking
        fixture.Bookings.FindBookingById(7)
            .Returns(Task.FromResult<Booking?>(booking));

        // Configure the booking repository to simulate a successful deletion
        fixture.Bookings.Delete(7)
            .Returns(Task.FromResult(true));

        // Act: Attempt to cancel booking 7 as its organiser (student with ID 12)
        var result = await fixture.Service.TryCancelBooking(7, 12, Now);

        // Assert
        // Verify that the booking cancellation was successful
        Assert.Equal(ResultsFromCancellation.Cancelled, result);

        // Verify that the booking was deleted exactly once
        await fixture.Bookings.Received(1).Delete(7);

        // Verify that the database transaction was committed exactly once
        await fixture.Transaction.Received(1)
            .CommitAsync(Arg.Any<CancellationToken>());
    }

    [Theory]
    [InlineData(false)] // Cancellation exactly at the scheduled start time
    [InlineData(true)]  // Cancellation after the scheduled start time
    public async Task TryCancelBooking_Negative_ReturnsAlreadyStarted(bool afterStart)
    {
        // Arrange: Create the test fixture with the required mocked dependencies
        var fixture = CreateFixture();

        // Create an existing booking with booking ID 7 and assign student 12 as its organiser
        var booking = NewBooking();
        booking.BookingId = 7;
        booking.OrganiserStudentId = 12;

        // Configure the booking repository to return the existing booking
        fixture.Bookings.FindBookingById(7)
            .Returns(Task.FromResult<Booking?>(booking));

        // Set the cancellation time to either the scheduled start time or one minute after the scheduled start time
        var cancellationTime = afterStart
        ? booking.StartUtc.AddMinutes(1)
        : booking.StartUtc;

        // Act: Attempt to cancel booking
        var result = await fixture.Service.TryCancelBooking(7, 12, cancellationTime);

        // Assert
        // Verify that cancellation is refused because the booking has started
        // At the start time or later, the organiser must use the booking’s end flow instead
        Assert.Equal(ResultsFromCancellation.AlreadyStarted, result);

        // Verify that the booking is not deleted.
        await fixture.Bookings.DidNotReceive()
            .Delete(Arg.Any<int>());
    }

    // Helper method to create a new booking with default properties
    private static Booking NewBooking() => new()
    {
        RoomId = 1,
        StartUtc = Now.AddHours(1),
        EndUtc = Now.AddHours(2)
    };

    private static Fixture CreateFixture()
    {
        var bookings = Substitute.For<IBookingRepository>();
        var rooms = Substitute.For<IRoomRepository>();
        var participants = Substitute.For<IParticipantRepository>();
        var attendanceRepository = Substitute.For<IAttendanceRepository>();
        var students = Substitute.For<IStudentRepository>();
        var attendance = Substitute.For<IAttendanceService>();
        var transaction = Substitute.For<IDbContextTransaction>();

        bookings.StartTransaction().Returns(Task.FromResult(transaction));
        participants.StartTransaction().Returns(Task.FromResult(transaction));
        attendance.ProcessDueRelease(Arg.Any<DateTime>()).Returns(Task.FromResult(0));

        return new Fixture(
            new BookingService(bookings, rooms, participants, attendanceRepository, students, attendance),
            bookings, rooms, transaction);
    }

    private sealed record Fixture(
        BookingService Service,
        IBookingRepository Bookings,
        IRoomRepository Rooms,
        IDbContextTransaction Transaction);
}
