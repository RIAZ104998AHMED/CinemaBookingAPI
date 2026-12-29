
using CinemaApi.Models;

namespace CinemaApi.Patterns.Strategy
{
    public interface ITicketPricingStrategy
    {
        string Category { get; }

        int CalculatePrice(Session session);
    }
}
