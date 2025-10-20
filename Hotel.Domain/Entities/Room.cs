using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HotelBooking.Domain.Entities
{
    public class Room
    {
     
        public Guid Id { get; set; }
        public string Name { get; set; }
        public int Capacity { get; set; }

        private readonly List<Booking> _bookings = new();

        public void AddBooking(Booking booking)
        {
            if (_bookings.Any(b => b.OverlapsWith(booking)))
                throw new InvalidOperationException("Booking overlaps with an existing reservation.");

            _bookings.Add(booking);
        }

      


    }
}
