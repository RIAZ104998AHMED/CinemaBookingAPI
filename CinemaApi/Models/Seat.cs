
using System.Collections.Generic;

namespace CinemaApi.Models
{
    public class Seat
    {
        public int Id { get; set; }

        public int SectionId { get; set; }

        public int RowNumber { get; set; }

        public int SeatNumber { get; set; }

        // Section containing this seat.
        public Section Section { get; set; } = null!;

        // Bookings that reference this seat.
        public ICollection<BookingSeat> BookingSeats { get; set; }
            = new List<BookingSeat>();
    }
}
// like, seat id 25 means
// seat id 25, row 5, seat 5 in section stalls of hall 1\
