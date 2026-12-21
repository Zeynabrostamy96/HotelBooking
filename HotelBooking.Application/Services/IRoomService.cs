using HotelBooking.Application.Dtos;
using HotelBooking.Domain.Entities;

namespace HotelBooking.Application.Services
{
    public interface IRoomService
    {
        Guid CreateRoom(CreateRoomRequest request);
        Room GetRoom(Guid roomId);
        IReadOnlyList<Room> GetAllRooms();
        Guid BookRoom(Guid roomId, DateTime startDate, DateTime endDate);
        IReadOnlyCollection<Booking> GetRoomBookings(Guid roomId);
    }
}
