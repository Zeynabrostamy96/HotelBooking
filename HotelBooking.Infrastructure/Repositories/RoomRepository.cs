using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace HotelBooking.Infrastructure.Repositories
{
    public class RoomRepository : IRoomRepository
    {
        private static readonly List<Room> _rooms = new();
        public void Add(Room room)
        {
           _rooms.Add(room);
        }

        public List<Room> GetAllRoom()
        {
            return _rooms.ToList();
        }

        public Room GetById(Guid id)
        {
            return _rooms.Where(r => r.Id == id).FirstOrDefault();
        }
    }
}
