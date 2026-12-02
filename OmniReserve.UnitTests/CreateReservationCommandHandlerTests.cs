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
        var roomId = Guid.NewGuid();
        var userId = Guid.NewGuid();
        var startDate = DateTime.UtcNow.AddDays(1);
        var endDate = DateTime.UtcNow.AddDays(3);

        reservationRepoMock
            .IsRoomAvailableAsync(roomId, startDate, endDate)
            .Returns(true);

        var handler = new CreateReservationCommandHandler(reservationRepoMock);
        var command = new CreateReservationCommand(
            roomId,
            userId,
            startDate,
            endDate,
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
        var roomId = Guid.NewGuid();
        var userId = Guid.NewGuid();
        var startDate = DateTime.UtcNow.AddDays(1);
        var endDate = DateTime.UtcNow.AddDays(3);

        reservationRepoMock
            .IsRoomAvailableAsync(roomId, startDate, endDate)
            .Returns(false);

        var handler = new CreateReservationCommandHandler(reservationRepoMock);
        var command = new CreateReservationCommand(
            roomId,
            userId,
            startDate,
            endDate,
            200m);

        // Act
        var act = () => handler.Handle(command, CancellationToken.None);

        // Assert
        await Assert.ThrowsAsync<InvalidOperationException>(act);
        await reservationRepoMock.DidNotReceive().AddAsync(Arg.Any<Reservation>());
    }
}