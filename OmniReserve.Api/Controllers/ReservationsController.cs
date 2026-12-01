using System.Security.Claims;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OmniReserve.Application.Reservations.Commands.CreateReservation;
using OmniReserve.Application.Reservations.Queries.GetAllReservations;
using OmniReserve.Domain.Constants;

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

        if (string.IsNullOrWhiteSpace(userIdClaim) || !Guid.TryParse(userIdClaim, out Guid userId))
        {
            return Unauthorized();
        }

        var command = new CreateReservationCommand(
            request.RoomId,
            userId,
            request.StartDate,
            request.EndDate,
            request.TotalPrice);

        var result = await _sender.Send(command, cancellationToken);
        return Ok(result);
    }

    [HttpGet("all")]
    [Authorize(Roles = Roles.Admin)]
    public async Task<IActionResult> GetAllReservations(CancellationToken cancellationToken)
    {
        var result = await _sender.Send(new GetAllReservationsQuery(), cancellationToken);
        return Ok(result);
    }
}

public sealed record CreateReservationRequest(
    Guid RoomId,
    DateTime StartDate,
    DateTime EndDate,
    decimal TotalPrice);