using HotelBooking.Domain.Entities;
using HotelBooking.Domain.Exceptions;
using Xunit;

namespace HotelBooking.Tests
{
    public class RoomTests
    {
        private static Room NewRoom() => new(Guid.NewGuid(), "Room 101", 2);

        [Theory]
        [InlineData("", 2)]
        [InlineData("   ", 2)]
        [InlineData("Room 101", 0)]
        [InlineData("Room 101", -1)]
        public void Constructor_ShouldThrow_WhenNameOrCapacityIsInvalid(string name, int capacity)
        {
            Assert.Throws<ArgumentException>(() => new Room(Guid.NewGuid(), name, capacity));
        }

        [Fact]
        public void AddBooking_ShouldAddBookings_ThatDoNotOverlap()
        {
            var room = NewRoom();

            room.AddBooking(Booking.Create(new DateTime(2025, 10, 1), new DateTime(2025, 10, 5), room.Id));
            room.AddBooking(Booking.Create(new DateTime(2025, 10, 5), new DateTime(2025, 10, 8), room.Id));

            Assert.Equal(2, room.Bookings.Count);
        }

        [Fact]
        public void AddBooking_ShouldThrow_WhenBookingOverlapsAnExistingOne()
        {
            var room = NewRoom();
            room.AddBooking(Booking.Create(new DateTime(2025, 10, 1), new DateTime(2025, 10, 5), room.Id));

            var overlapping = Booking.Create(new DateTime(2025, 10, 4), new DateTime(2025, 10, 6), room.Id);

            Assert.Throws<BookingConflictException>(() => room.AddBooking(overlapping));
            Assert.Single(room.Bookings);
        }

        [Fact]
        public void AddBooking_ShouldThrow_WhenBookingBelongsToAnotherRoom()
        {
            var room = NewRoom();
            var booking = Booking.Create(new DateTime(2025, 10, 1), new DateTime(2025, 10, 5), Guid.NewGuid());

            Assert.Throws<ArgumentException>(() => room.AddBooking(booking));
        }

        [Fact]
        public void AddBooking_ShouldAcceptOnlyOneBooking_WhenSameDatesAreBookedConcurrently()
        {
            var room = NewRoom();
            var succeeded = 0;

            Parallel.For(0, 100, _ =>
            {
                try
                {
                    room.AddBooking(Booking.Create(new DateTime(2025, 10, 1), new DateTime(2025, 10, 5), room.Id));
                    Interlocked.Increment(ref succeeded);
                }
                catch (BookingConflictException)
                {
                }
            });

            Assert.Equal(1, succeeded);
            Assert.Single(room.Bookings);
        }
    }
}
