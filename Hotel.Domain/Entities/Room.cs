namespace HotelBooking.Domain.Entities
{
    public class Room
    {

        public Guid Id { get; private set; }
        public string Name { get; private set; }
        public int Capacity { get; private set; }

        private readonly List<Booking> _bookings = new();
        public IReadOnlyCollection<Booking> Bookings => _bookings.AsReadOnly();

        public Room(Guid id, string name, int capacity)
        {
            Id = id;
            Name = name;
            Capacity = capacity;
        }


        public void AddBooking(Booking booking)
        {
            if (_bookings.Any(b => b.OverlapsWith(booking)))
                throw new InvalidOperationException("Booking overlaps with an existing reservation.");

            _bookings.Add(booking);
        }




    }
}
