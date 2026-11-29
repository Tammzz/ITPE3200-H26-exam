using Microsoft.EntityFrameworkCore.Storage;
using NSubstitute;
using RoomBooking.DAL;
using RoomBooking.Models;
using RoomBooking.Service;

namespace Subapp_1.Tests;

// An eligible joined member checks in when the booking is open and the room is available.
public class AttendanceServiceTests
{
    [Fact]
    public async Task TryCheckIn_Positive_StartsAttendance()
    {
        var bookings = Substitute.For<IBookingRepository>();
        var participants = Substitute.For<IParticipantRepository>();
        var attendances = Substitute.For<IAttendanceRepository>();
        var transaction = Substitute.For<IDbContextTransaction>();
        var now = new DateTime(2026, 11, 29, 9, 0, 0, DateTimeKind.Utc);


        var booking = new Booking
        {
            BookingId = 5,
            RoomId = 2,
            StartUtc = now,
            EndUtc = now.AddHours(1),
            AttendanceRulesApply = false
        };


        var participation = new BookingParticipant
        {
            BookingParticipantId = 8,
            BookingId = 5,
            StudentId = 20,
            Status = ParticipantStatus.Joined
        };

        bookings.FindBookingById(5).Returns(Task.FromResult<Booking?>(booking));
        bookings.IsRoomInUseByAnotherBooking(2, 5, now).Returns(Task.FromResult(false));
        participants.StartTransaction().Returns(Task.FromResult(transaction));
        participants.FindParticipation(5, 20).Returns(Task.FromResult<BookingParticipant?>(participation));
        attendances.FindOpenAttendance(8).Returns(Task.FromResult<BookingAttendance?>(null));
        attendances.IsRoomOccupied(2, now, 5).Returns(Task.FromResult(false));

        var result = await new AttendanceService(bookings, participants, attendances)
            .TryCheckIn(5, 20, now);

        Assert.Equal(AttendanceCheckResult.Success, result);
        await attendances.Received(1).StartAttendance(8, now);
        await transaction.Received(1).CommitAsync(Arg.Any<CancellationToken>());
    }
}
