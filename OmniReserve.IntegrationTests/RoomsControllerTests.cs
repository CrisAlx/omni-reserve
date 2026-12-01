using System.Net;
using System.Text;
using Xunit;

namespace OmniReserve.IntegrationTests;

public class RoomsControllerTests
{
    [Fact]
    public async Task GetRooms_ReturnsOkStatusCode()
    {
        await using var factory = new OmniReserveWebApplicationFactory();
        using var client = factory.CreateClient();

        var response = await client.GetAsync("/api/rooms");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task GetRoomById_WhenRoomDoesNotExist_ReturnsNotFound()
    {
        await using var factory = new OmniReserveWebApplicationFactory();
        using var client = factory.CreateClient();

        var response = await client.GetAsync($"/api/rooms/{Guid.NewGuid()}");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task CreateRoom_WithInvalidJson_ReturnsBadRequest()
    {
        await using var factory = new OmniReserveWebApplicationFactory();
        using var client = factory.CreateClient();
        using var content = new StringContent(
            """{"roomNumber":"","type":999,"pricePerNight":-100}""",
            Encoding.UTF8,
            "application/json");

        var response = await client.PostAsync("/api/rooms", content);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task CreateRoom_ReturnsCreatedResponse()
    {
        await using var factory = new OmniReserveWebApplicationFactory();
        using var client = factory.CreateClient();
        using var content = new StringContent(
            """{"roomNumber":"999","type":2,"pricePerNight":500}""",
            Encoding.UTF8,
            "application/json");

        var response = await client.PostAsync("/api/rooms", content);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.NotNull(response.Headers.Location);
        Assert.Contains("/api/rooms/", response.Headers.Location!.ToString(), StringComparison.OrdinalIgnoreCase);
    }
}