using Microsoft.EntityFrameworkCore.Storage;
using NSubstitute;
using RoomBooking.DAL;
using RoomBooking.Models;
using RoomBooking.Service;

namespace Subapp_1.Tests;

public class ParticipationServiceTests
{
    private static readonly DateTime Now = new(2026, 11, 29, 8, 0, 0, DateTimeKind.Utc);

    [Fact]
    public async Task TryJoinBooking_Positive_AddsParticipant()
    {
        // Arrange: Create a booking fixture with a capacity of 3 participants
        var fixture = CreateFixture(capacity: 3);

        // Act: Attempt to insert student into the booking
        var result = await fixture.Service.TryJoinBooking(4, 20, Now);

        // Assert: Verify that the student successfully joined the booking
        Assert.Equal(ResultsFromParticipation.Joined, result);

        // Assert: Verify that AddParticipation was called exactly once with the expected booking ID, student ID, and participant status.
        await fixture.Participants.Received(1).AddParticipation(
            Arg.Is<BookingParticipant>(participant =>
                participant.BookingId == 4 &&
                participant.StudentId == 20 &&
                participant.Status == ParticipantStatus.Joined));
    }

    [Fact]
    public async Task TryJoinBooking_Negative_PublicBookingIsFull()
    {
        // Arrange: Create a booking fixture with a capacity of 1 participant
        var fixture = CreateFixture(capacity: 1);

        // Arrange: Set up the booking to already have one joined participant
        var existingParticipant = new BookingParticipant
        {
            StudentId = 30,
            Status = ParticipantStatus.Joined
        };

        fixture.Participants.GetParticipantsForBooking(4)
            .Returns(Task.FromResult<IEnumerable<BookingParticipant>>(
                [existingParticipant]));

        // Act: Attempt to insert another student into the full booking
        var result = await fixture.Service.TryJoinBooking(4, 20, Now);

        // Assert: Verify that the operation returns Full.
        Assert.Equal(ResultsFromParticipation.Full, result);

        // Assert: Verify that no new participant is added to the full booking.
        await fixture.Participants.DidNotReceive()
            .AddParticipation(Arg.Any<BookingParticipant>());
    }

    // Helper method to create a fixture with a specified booking capacity
    private static Fixture CreateFixture(int capacity)
    {
        // Create mock implementations of the required interfaces using NSubstitute.
        var bookings = Substitute.For<IBookingRepository>();
        var participants = Substitute.For<IParticipantRepository>();
        var students = Substitute.For<IStudentRepository>();
        var attendance = Substitute.For<IAttendanceService>();
        var transaction = Substitute.For<IDbContextTransaction>();
        
        // Set up the booking with predefined properties
        var booking = new Booking
        {
            BookingId = 4,
            StartUtc = Now,
            EndUtc = Now.AddHours(1),
            Visibility = BookingVisibility.Public,
            Room = new Room { RoomId = 1, Capacity = capacity }
        };

        bookings.FindBookingById(4).Returns(Task.FromResult<Booking?>(booking)); //  Configure the booking repository to return the test booking by ID
        participants.StartTransaction().Returns(Task.FromResult(transaction)); // Configure the participant repository to return a mock transaction
        
        // Simulation data for Student with ID 20, who is attempting to join booking with ID 4
        participants.FindParticipation(4, 20).Returns(Task.FromResult<BookingParticipant?>(null)); // no existing record of participation for this student in this booking
        participants.HasJoinedOverlappingBooking(20, 4, booking.StartUtc, booking.EndUtc, Now)
            .Returns(Task.FromResult(false)); // no overlapping booking for this student
        participants.GetParticipantsForBooking(4)
            .Returns(Task.FromResult<IEnumerable<BookingParticipant>>([])); // no existing participants in this booking
        attendance.ProcessDueReleaseInTransaction(4, Now).Returns(Task.FromResult(false)); // no due release processed for this booking

        // Return a fixture containing the ParticipationService and the mocked participant repository
        return new Fixture(
            new ParticipationService(bookings, participants, students, attendance),
            participants);
    }

    private sealed record Fixture(ParticipationService Service, IParticipantRepository Participants);
}
