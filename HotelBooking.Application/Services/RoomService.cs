using HotelBooking.Application.Abstractions;
using HotelBooking.Application.Dtos;
using HotelBooking.Application.Exceptions;
using HotelBooking.Domain.Entities;

namespace HotelBooking.Application.Services
{
    public class RoomService : IRoomService
    {
        private readonly IRoomRepository _roomRepository;

        public RoomService(IRoomRepository roomRepository)
        {
            _roomRepository = roomRepository;
        }

        public Guid CreateRoom(CreateRoomRequest request)
        {
            var room = new Room(Guid.NewGuid(), request.Name, request.Capacity);
            _roomRepository.Add(room);
            return room.Id;
        }

        public Room GetRoom(Guid roomId)
        {
            return _roomRepository.GetById(roomId) ?? throw new RoomNotFoundException(roomId);
        }

        public IReadOnlyList<Room> GetAllRooms()
        {
            return _roomRepository.GetAll();
        }

        public Guid BookRoom(Guid roomId, DateTime startDate, DateTime endDate)
        {
            var room = GetRoom(roomId);

            var booking = Booking.Create(startDate, endDate, roomId);
            room.AddBooking(booking);

            return booking.Id;
        }

        public IReadOnlyCollection<Booking> GetRoomBookings(Guid roomId)
        {
            return GetRoom(roomId).Bookings;
        }
    }
}
