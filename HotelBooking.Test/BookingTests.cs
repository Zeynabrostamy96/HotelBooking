using HotelBooking.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using Xunit;

namespace HotelBooking.Test
{
    
    public class BookingTests
    {
        [Fact]
        public void OverlapsWith_ShouldReturnTrue_WhenBookingsOverlap()
        {
            var booking1 = new Booking(new DateTime(2025, 10, 1), new DateTime(2025, 10, 5), Guid.NewGuid());
            var booking2 = new Booking(new DateTime(2025, 10, 3), new DateTime(2025, 10, 7), Guid.NewGuid());

            Assert.True(booking1.OverlapsWith(booking2));
            Assert.True(booking2.OverlapsWith(booking1));
        }

        [Fact]
        public void OverlapsWith_ShouldReturnFalse_WhenBookingsDoNotOverlap()
        {
            var booking1 = new Booking(new DateTime(2025, 10, 1), new DateTime(2025, 10, 5), Guid.NewGuid());
            var booking2 = new Booking(new DateTime(2025, 10, 5), new DateTime(2025, 10, 10), Guid.NewGuid());

            Assert.False(booking1.OverlapsWith(booking2));
        }


    }
}
