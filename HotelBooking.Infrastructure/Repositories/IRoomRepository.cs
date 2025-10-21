using HotelBooking.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HotelBooking.Infrastructure.Repositories
{
    public  interface IRoomRepository
    {
        Room GetById(Guid id);
        List<Room> GetAllRoom();
        void Add(Room room);
        List<Booking> GetRoomBookings(Guid roomId);
    }
}
