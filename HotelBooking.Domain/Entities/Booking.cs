namespace HotelBooking.Domain.Entities
{
    public class Booking
    {
        public Booking(DateTime startDate, DateTime endDate, Guid roomId)
        {
            Id = Guid.NewGuid();
            StartDate = startDate;
            EndDate = endDate;
            RoomId = roomId;
        }

        public Guid Id { get; private set; }
        public DateTime StartDate { get; private set; }
        public DateTime EndDate { get; private set; }
        public Guid RoomId { get; private set; }

        public static Booking Create(DateTime startDate, DateTime endDate, Guid roomId)
        {
            if (endDate <= startDate)
                throw new ArgumentException("End date must be after start date.");

            return new Booking(startDate, endDate, roomId);
        }

        // A booking that starts on the day another one ends does not overlap it.
        public bool OverlapsWith(Booking other)
        {
            return StartDate < other.EndDate && EndDate > other.StartDate;
        }
    }
}
