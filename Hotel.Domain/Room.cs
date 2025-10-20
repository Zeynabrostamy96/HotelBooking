using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HotelBooking.Domain
{
    public class Room
    {
        [Key]
        public int Id { get; set; }
        public string Name { get; set; }
        public int Capacity { get; set; }

        public void AddBooking(Booking booking)
        {
            if (_bookings.Any(b => b.OverlapsWith(booking)))
                throw new InvalidOperationException("Booking overlaps with an existing reservation.");

            _bookings.Add(booking);
        }

        #region Navigation
        public virtual ICollection<Booking> Bookings { get; set; }

        #endregion



    }
}
