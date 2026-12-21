using HotelBooking.Application.Dtos;
using HotelBooking.Application.Exceptions;
using HotelBooking.Application.Services;
using HotelBooking.Infrastructure.Repositories;
using Xunit;

namespace HotelBooking.Tests
{
    public class RoomServiceTests
    {
        private readonly RoomService _service = new(new RoomRepository());

        [Fact]
        public void CreateRoom_ShouldStoreTheRoom()
        {
            var roomId = _service.CreateRoom(new CreateRoomRequest("Room 101", 2));

            var room = _service.GetRoom(roomId);
            Assert.Equal("Room 101", room.Name);
            Assert.Equal(2, room.Capacity);
        }

        [Fact]
        public void BookRoom_ShouldReturnTheBookingId_AndStoreTheBooking()
        {
            var roomId = _service.CreateRoom(new CreateRoomRequest("Room 101", 2));

            var bookingId = _service.BookRoom(roomId, new DateTime(2025, 10, 1), new DateTime(2025, 10, 5));

            var booking = Assert.Single(_service.GetRoomBookings(roomId));
            Assert.Equal(bookingId, booking.Id);
        }

        [Fact]
        public void BookRoom_ShouldThrowRoomNotFound_WhenRoomDoesNotExist()
        {
            Assert.Throws<RoomNotFoundException>(() =>
                _service.BookRoom(Guid.NewGuid(), new DateTime(2025, 10, 1), new DateTime(2025, 10, 5)));
        }

        [Fact]
        public void GetRoomBookings_ShouldThrowRoomNotFound_WhenRoomDoesNotExist()
        {
            Assert.Throws<RoomNotFoundException>(() => _service.GetRoomBookings(Guid.NewGuid()));
        }
    }
}
