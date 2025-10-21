
using HotelBooking.Application.DTos;
using HotelBooking.Domain;
using HotelBooking.Domain.Entities;
using HotelBooking.Infrastructure.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HotelBooking.Application.Services
{
    public class RoomService : IRoomService
    {
        private readonly IRoomRepository _roomRepository;

        public RoomService(IRoomRepository roomRepository)
        {
            _roomRepository = roomRepository;
        }

        public Guid BookRoom(Guid roomId, DateTime startDate, DateTime endDate)
        {
            var room = _roomRepository.GetById(roomId);
            if (room == null)
                throw new Exception("Room not found");

 
            var booking = Booking.Create(startDate, endDate, roomId);

           
            room.AddBooking(booking);

            return booking.Id;
        }

        public Guid CreateRoom(CreateRoomRequest createRoom)
        {
            var room = new Room( Guid.NewGuid(), createRoom.Name, createRoom.Capacity);
            _roomRepository.Add(room);
            return room.Id;
        }

        public List<Room> GetAllRooms()
        {
            return _roomRepository.GetAllRoom();
        }

        public List<Booking> GetRoomBookings(Guid roomId)
        {
            var room = _roomRepository.GetById(roomId);
            return room.Bookings.ToList();
        }
    }
}
