using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HotelBooking.Application.Services
{
    public interface IRoomService
    {
        Guid CreateRoom(string name, int capacity);
        Guid BookRoom(Guid roomId, DateTime startDate, DateTime endDate);
        List<Booking> GetRoomBookings(Guid roomId);
        List<Room> GetAllRooms();
    }
}
