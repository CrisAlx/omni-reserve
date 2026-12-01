using System.Security.Claims;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OmniReserve.Application.Reservations.Commands.CreateReservation;

namespace OmniReserve.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public sealed class ReservationsController : ControllerBase
{
    private readonly ISender _sender;

    public ReservationsController(ISender sender)
    {
        _sender = sender;
    }

    [HttpPost]
    public async Task<IActionResult> Create(
        [FromBody] CreateReservationRequest request,
        CancellationToken cancellationToken)
    {
        var userIdClaim = HttpContext.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        Guid userId = Guid.Parse(userIdClaim!);

        var command = new CreateReservationCommand(
            request.RoomId,
            request.StartDate,
            request.EndDate,
            request.UserId);

        var result = await _sender.Send(command, cancellationToken);
        return Ok(result);
    }
}

public sealed record CreateReservationRequest(
    Guid RoomId,
    DateTime StartDate,
    DateTime EndDate,
    Guid UserId);