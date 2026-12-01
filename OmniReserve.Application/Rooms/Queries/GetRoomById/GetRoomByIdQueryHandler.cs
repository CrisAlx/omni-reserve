using System.Text.Json;
using MediatR;
using Microsoft.Extensions.Caching.Distributed;
using OmniReserve.Application.Common.Interfaces;
using OmniReserve.Domain.Entities;

namespace OmniReserve.Application.Rooms.Queries.GetRoomById;

public class GetRoomByIdQueryHandler : IRequestHandler<GetRoomByIdQuery, RoomResponseDto>
{
    private const string CACHE_KEY_PREFIX = "room_";

    private readonly IRoomRepository _roomRepository;
    private readonly IDistributedCache _cache;

    public GetRoomByIdQueryHandler(IRoomRepository roomRepository, IDistributedCache cache)
    {
        _roomRepository = roomRepository;
        _cache = cache;
    }

    public async Task<RoomResponseDto> Handle(GetRoomByIdQuery request, CancellationToken cancellationToken)
    {
        var cacheKey = $"{CACHE_KEY_PREFIX}{request.RoomId}";
        var cachedRoom = await _cache.GetStringAsync(cacheKey, cancellationToken);

        if (!string.IsNullOrEmpty(cachedRoom))
        {
            var deserializedRoom = JsonSerializer.Deserialize<RoomResponseDto>(cachedRoom);
            if (deserializedRoom is not null)
            {
                return deserializedRoom;
            }
        }

        var room = await _roomRepository.GetByIdAsync(request.RoomId);
        if (room is null)
        {
            throw new KeyNotFoundException($"No se encontró la habitación con el ID {request.RoomId}.");
        }

        var roomResponseDto = MapToResponseDto(room);

        var options = new DistributedCacheEntryOptions
        {
            AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(5)
        };

        var serializedRoom = JsonSerializer.Serialize(roomResponseDto);
        await _cache.SetStringAsync(cacheKey, serializedRoom, options, cancellationToken);

        return roomResponseDto;
    }

    private static RoomResponseDto MapToResponseDto(Room room)
    {
        return new RoomResponseDto(
            room.Id,
            room.RoomNumber,
            room.Type.ToString(),
            room.PricePerNight,
            room.IsAvailable
        );
    }
}