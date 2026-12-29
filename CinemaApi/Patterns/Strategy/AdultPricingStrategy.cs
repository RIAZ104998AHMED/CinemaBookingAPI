
using CinemaApi.Models;

namespace CinemaApi.Patterns.Strategy
{
    public class AdultPricingStrategy : ITicketPricingStrategy
    {
        public string Category => "Adult";

        public int CalculatePrice(Session session)
        {
            return session.BasePrice;
        }
    }
}
