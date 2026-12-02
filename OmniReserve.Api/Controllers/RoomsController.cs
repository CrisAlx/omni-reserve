// En OmniReserve.Api/Controllers/RoomsController.cs
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using OmniReserve.Application.Rooms.Commands.CreateRoom;
using OmniReserve.Application.Rooms.Queries.GetRoomById;

namespace OmniReserve.Api.Controllers;

[EnableRateLimiting("GlobalLimit")]
[ApiController]
[Route("api/[controller]")]
public class RoomsController : ControllerBase
{
    private readonly ISender _sender;

    public RoomsController(ISender sender)
    {
        _sender = sender;
    }

    /// <summary>
    /// Crea una nueva habitación en el sistema.
    /// </summary>
    [HttpPost]
    [ProducesResponseType(typeof(Guid), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status429TooManyRequests)]
    public async Task<IActionResult> CreateRoom([FromBody] CreateRoomCommand command)
    {
        var resultado = await _sender.Send(command);
        return CreatedAtAction(nameof(GetRoom), new { id = resultado }, resultado);
    }

    /// <summary>
    /// Devuelve el catálogo de habitaciones registradas.
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(List<RoomResponseDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status429TooManyRequests)]
    public async Task<IActionResult> GetRooms()
    {
        var query = new GetAllRoomsQuery();
        var result = await _sender.Send(query);
        return Ok(result);
    }

    /// <summary>
    /// Obtiene el detalle de una habitación por su identificador único.
    /// </summary>
    [HttpGet("{id}")]
    [ProducesResponseType(typeof(RoomResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status429TooManyRequests)]
    public async Task<IActionResult> GetRoom(Guid id)
    {
        var query = new GetRoomByIdQuery { RoomId = id };
        var result = await _sender.Send(query);

        if (result is null)
        {
            return NotFound();
        }

        return Ok(result);
    }
}