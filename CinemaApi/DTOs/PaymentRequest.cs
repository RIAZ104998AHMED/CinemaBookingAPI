
namespace CinemaApi.DTOs
{
    public class PaymentRequest
    {
        public int BookingId { get; set; }

        public decimal Amount { get; set; }

        public string Currency { get; set; } = "RUB";
    }
}
