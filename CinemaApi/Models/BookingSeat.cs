
namespace CinemaApi.Models
{
    public class BookingSeat
    {
        public int Id { get; set; }

        public int BookingId { get; set; }

        public int SeatId { get; set; }

        public string Category { get; set; } = string.Empty;

        public int Price { get; set; }

        // The booking that contains this seat.
        public Booking Booking { get; set; } = null!;

        //  physical seat that is being booked.
        public Seat Seat { get; set; } = null!;
    }
}
