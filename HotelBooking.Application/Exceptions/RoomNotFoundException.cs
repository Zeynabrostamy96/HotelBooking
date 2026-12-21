namespace HotelBooking.Application.Exceptions
{
    public class RoomNotFoundException : Exception
    {
        public RoomNotFoundException(Guid roomId)
            : base($"Room {roomId} was not found.")
        {
            RoomId = roomId;
        }

        public Guid RoomId { get; }
    }
}
