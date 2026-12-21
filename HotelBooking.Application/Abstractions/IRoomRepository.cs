using HotelBooking.Domain.Entities;

namespace HotelBooking.Application.Abstractions
{
    // Defined in the Application layer and implemented in Infrastructure,
    // so the use cases do not depend on how rooms are stored.
    public interface IRoomRepository
    {
        Room? GetById(Guid id);
        IReadOnlyList<Room> GetAll();
        void Add(Room room);
    }
}
