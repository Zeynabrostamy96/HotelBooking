using System.ComponentModel.DataAnnotations;

namespace HotelBooking.Domain.Entities
{
    public class Booking
    {
     
        public Guid Id { get; private set; }
        public DateTime StartDate { get; private set; }
        public DateTime EndDate { get; private set; }
        public Guid RoomId { get; private set; }

        public Booking()
        {

        }

        public Booking(DateTime startDate, DateTime endDate, Guid roomId)
        {
            Id = Guid.NewGuid();
            StartDate = startDate;
            EndDate = endDate;
            RoomId = roomId;
        }

        public static Booking Create(DateTime startDate, DateTime endDate, Guid roomId)
        {
            if (endDate <= startDate)
                throw new ArgumentException("End date must be after start date.");

            return new Booking(startDate, endDate, roomId);
        }

        public bool OverlapsWith(Booking other)
        {
            return StartDate < other.EndDate && EndDate > other.StartDate;
        }





    }
}
