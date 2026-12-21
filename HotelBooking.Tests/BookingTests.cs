using HotelBooking.Domain.Entities;
using Xunit;

namespace HotelBooking.Tests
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
        public void OverlapsWith_ShouldReturnFalse_WhenOneEndsOnTheDayTheOtherStarts()
        {
            var booking1 = new Booking(new DateTime(2025, 10, 1), new DateTime(2025, 10, 5), Guid.NewGuid());
            var booking2 = new Booking(new DateTime(2025, 10, 5), new DateTime(2025, 10, 10), Guid.NewGuid());

            Assert.False(booking1.OverlapsWith(booking2));
            Assert.False(booking2.OverlapsWith(booking1));
        }

        [Fact]
        public void OverlapsWith_ShouldReturnTrue_WhenOneBookingContainsTheOther()
        {
            var outer = new Booking(new DateTime(2025, 10, 1), new DateTime(2025, 10, 10), Guid.NewGuid());
            var inner = new Booking(new DateTime(2025, 10, 3), new DateTime(2025, 10, 4), Guid.NewGuid());

            Assert.True(outer.OverlapsWith(inner));
            Assert.True(inner.OverlapsWith(outer));
        }

        [Fact]
        public void Create_ShouldThrow_WhenEndDateIsBeforeStartDate()
        {
            Assert.Throws<ArgumentException>(() =>
                Booking.Create(new DateTime(2025, 10, 5), new DateTime(2025, 10, 1), Guid.NewGuid()));
        }

        [Fact]
        public void Create_ShouldThrow_WhenEndDateEqualsStartDate()
        {
            var date = new DateTime(2025, 10, 5);

            Assert.Throws<ArgumentException>(() => Booking.Create(date, date, Guid.NewGuid()));
        }
    }
}
