using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HotelBooking.Domain
{
    public class Booking
    {
        public Guid Id { get; private set; }
        public DateTime StartDate { get; private set; }
        public DateTime EndDate { get; private set; }
        public int RoomId { get; private set; }

        public Booking()
        {
            
        }

        public Booking(DateTime startDate, DateTime endDate, int roomId)
        {
            Id = Guid.NewGuid();
            StartDate = startDate;
            EndDate = endDate;
            RoomId = roomId;
        }

        public static Booking Create(DateTime startDate, DateTime endDate, int roomId)
        {
            if (endDate <= startDate)
                throw new ArgumentException("End date must be after start date.");

            return new Booking(startDate, endDate ,roomId);
        }

        public bool OverlapsWith(Booking other)
        {
            return StartDate < other.EndDate && EndDate > other.StartDate;
        }

        #region Navigation
        [ForeignKey(nameof(RoomId))]
        public Room Room { get; set; }
        #endregion



    }
}
