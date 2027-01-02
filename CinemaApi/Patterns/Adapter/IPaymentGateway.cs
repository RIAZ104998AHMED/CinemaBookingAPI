
using CinemaApi.DTOs;

namespace CinemaApi.Patterns.Adapter
{
    public interface IPaymentGateway
    {
        Task<PaymentResult> ProcessPaymentAsync(
            PaymentRequest request);
    }
}
