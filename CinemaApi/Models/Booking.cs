
using System.Collections.Generic;

namespace CinemaApi.Models
{
    public class Booking
    {
        public int Id { get; set; }

        public int SessionId { get; set; }

        public string Status { get; set; } = "Created";

        public int Total { get; set; }

        //  cinema session is associated with this booking.
        public Session Session { get; set; } = null!;

        // seats included in this booking.
        public ICollection<BookingSeat> BookingSeats { get; set; }
            = new List<BookingSeat>();
    }
}
//For example, a customer books two seats for Space Trip at 14:00.
// Booking Id 1, Session Id 1, Status Created, Total 680₽, seats 25,26
