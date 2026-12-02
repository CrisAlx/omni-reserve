using NSubstitute;
using OmniReserve.Application.Common.Interfaces;
using OmniReserve.Application.Reservations.Commands.CreateReservation;
using OmniReserve.Domain.Entities;
using Xunit;

namespace OmniReserve.UnitTests;

public class CreateReservationCommandHandlerTests
{
    [Fact]
    public async Task Handle_WhenValidCommand_ReturnsNewReservationId()
    {
        // Arrange
        var reservationRepoMock = Substitute.For<IReservationRepository>();
        reservationRepoMock
            .IsRoomAvailableAsync(Arg.Any<Guid>(), Arg.Any<DateTime>(), Arg.Any<DateTime>())
            .Returns(true);

        var handler = new CreateReservationCommandHandler(reservationRepoMock);
        var command = new CreateReservationCommand(
            Guid.NewGuid(),
            DateTime.UtcNow.AddDays(1),
            DateTime.UtcNow.AddDays(3),
            200m);

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.NotEqual(Guid.Empty, result);
        await reservationRepoMock.Received(1).AddAsync(Arg.Any<Reservation>());
    }

    [Fact]
    public async Task Handle_WhenRoomIsNotAvailable_ThrowsException()
    {
        // Arrange
        var reservationRepoMock = Substitute.For<IReservationRepository>();
        var command = new CreateReservationCommand(
            Guid.NewGuid(),
            DateTime.UtcNow.AddDays(1),
            DateTime.UtcNow.AddDays(3),
            200m);

        reservationRepoMock
            .IsRoomAvailableAsync(command.RoomId, command.StartDate, command.EndDate)
            .Returns(false);

        var handler = new CreateReservationCommandHandler(reservationRepoMock);

        // Act
        var act = () => handler.Handle(command, CancellationToken.None);

        // Assert
        await Assert.ThrowsAsync<Exception>(act);
        await reservationRepoMock.DidNotReceive().AddAsync(Arg.Any<Reservation>());
    }
}