using HotelBooking.Application.DTos;
using HotelBooking.Domain;
using HotelBooking.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HotelBooking.Application.Services
{
    public interface IRoomService
    {
        Guid CreateRoom(CreateRoomRequest createRoom);
        Guid BookRoom(Guid roomId, DateTime startDate, DateTime endDate);
        List<Booking> GetRoomBookings(Guid roomId);
        List<Room> GetAllRooms();
    }
}
