namespace OmniReserve.Application.Reservations.DTOs;

public sealed record ReservationDto(
    Guid Id,
    Guid RoomId,
    Guid UserId,
    DateTime StartDate,
    DateTime EndDate,
    decimal TotalPrice);