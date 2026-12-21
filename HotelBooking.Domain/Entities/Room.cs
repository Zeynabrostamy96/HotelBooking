using HotelBooking.Domain.Exceptions;

namespace HotelBooking.Domain.Entities
{
    public class Room
    {
        private readonly List<Booking> _bookings = new();
        private readonly object _bookingsLock = new();

        public Room(Guid id, string name, int capacity)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Room name is required.");

            if (capacity <= 0)
                throw new ArgumentException("Capacity must be greater than zero.");

            Id = id;
            Name = name;
            Capacity = capacity;
        }

        public Guid Id { get; private set; }
        public string Name { get; private set; }
        public int Capacity { get; private set; }

        // Returns a snapshot, so callers never enumerate the list while another request is adding to it.
        public IReadOnlyCollection<Booking> Bookings
        {
            get
            {
                lock (_bookingsLock)
                {
                    return _bookings.ToList().AsReadOnly();
                }
            }
        }

        public void AddBooking(Booking booking)
        {
            ArgumentNullException.ThrowIfNull(booking);

            if (booking.RoomId != Id)
                throw new ArgumentException("The booking belongs to a different room.");

            // The overlap check and the add must happen together, otherwise two requests
            // for the same dates could both pass the check.
            lock (_bookingsLock)
            {
                if (_bookings.Any(b => b.OverlapsWith(booking)))
                    throw new BookingConflictException();

                _bookings.Add(booking);
            }
        }
    }
}
