using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc.Testing;
using Xunit;

namespace HotelBooking.Tests
{
    // Starts the real API in memory and calls it over HTTP.
    public class RoomsApiTests : IClassFixture<WebApplicationFactory<Program>>
    {
        private readonly HttpClient _client;

        public RoomsApiTests(WebApplicationFactory<Program> factory)
        {
            _client = factory.CreateClient();
        }

        private async Task<Guid> CreateRoomAsync()
        {
            var response = await _client.PostAsJsonAsync("/Rooms", new { name = "Room 101", capacity = 2 });
            Assert.Equal(HttpStatusCode.Created, response.StatusCode);

            var body = await response.Content.ReadFromJsonAsync<CreatedRoom>();
            return body!.RoomId;
        }

        private Task<HttpResponseMessage> BookAsync(Guid roomId, string start, string end) =>
            _client.PostAsJsonAsync($"/Rooms/{roomId}/book", new { startDate = start, endDate = end });

        [Fact]
        public async Task CreateRoom_Returns201_WithLocationOfTheRoom()
        {
            var response = await _client.PostAsJsonAsync("/Rooms", new { name = "Room 101", capacity = 2 });

            Assert.Equal(HttpStatusCode.Created, response.StatusCode);
            Assert.NotNull(response.Headers.Location);
        }

        [Fact]
        public async Task CreateRoom_Returns400_WhenCapacityIsZero()
        {
            var response = await _client.PostAsJsonAsync("/Rooms", new { name = "Room 101", capacity = 0 });

            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        }

        [Fact]
        public async Task BookRoom_Returns200_ThenTheBookingIsListed()
        {
            var roomId = await CreateRoomAsync();

            var response = await BookAsync(roomId, "2025-10-01", "2025-10-05");
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);

            var bookings = await _client.GetFromJsonAsync<List<object>>($"/Rooms/{roomId}/bookings");
            Assert.Single(bookings!);
        }

        [Fact]
        public async Task BookRoom_Returns409_WhenDatesOverlap()
        {
            var roomId = await CreateRoomAsync();
            await BookAsync(roomId, "2025-10-01", "2025-10-05");

            var response = await BookAsync(roomId, "2025-10-03", "2025-10-07");

            Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
        }

        [Fact]
        public async Task BookRoom_Returns400_WhenEndDateIsBeforeStartDate()
        {
            var roomId = await CreateRoomAsync();

            var response = await BookAsync(roomId, "2025-10-05", "2025-10-01");

            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        }

        [Fact]
        public async Task BookRoom_Returns404_WhenRoomDoesNotExist()
        {
            var response = await BookAsync(Guid.NewGuid(), "2025-10-01", "2025-10-05");

            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        }

        [Fact]
        public async Task GetRoomBookings_Returns404_WhenRoomDoesNotExist()
        {
            var response = await _client.GetAsync($"/Rooms/{Guid.NewGuid()}/bookings");

            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        }

        private record CreatedRoom(Guid RoomId);
    }
}
