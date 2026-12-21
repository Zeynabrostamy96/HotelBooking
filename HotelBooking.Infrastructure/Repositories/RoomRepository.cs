using System.Collections.Concurrent;
using HotelBooking.Application.Abstractions;
using HotelBooking.Domain.Entities;

namespace HotelBooking.Infrastructure.Repositories
{
    // In-memory store. Registered as a singleton, so ConcurrentDictionary keeps it safe
    // when several requests read and write at the same time.
    public class RoomRepository : IRoomRepository
    {
        private readonly ConcurrentDictionary<Guid, Room> _rooms = new();

        public void Add(Room room)
        {
            if (!_rooms.TryAdd(room.Id, room))
                throw new InvalidOperationException($"A room with id {room.Id} already exists.");
        }

        public IReadOnlyList<Room> GetAll()
        {
            return _rooms.Values.ToList();
        }

        public Room? GetById(Guid id)
        {
            return _rooms.TryGetValue(id, out var room) ? room : null;
        }
    }
}
