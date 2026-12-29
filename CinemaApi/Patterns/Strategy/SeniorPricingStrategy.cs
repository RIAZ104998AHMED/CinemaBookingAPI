
using CinemaApi.Models;

namespace CinemaApi.Patterns.Strategy
{
    public class SeniorPricingStrategy : ITicketPricingStrategy
    {
        public string Category => "Senior";

        public int CalculatePrice(Session session)
        {
            decimal seniorPrice = session.BasePrice * 0.60m;

            return (int)Math.Round(
                seniorPrice,
                0,
                MidpointRounding.AwayFromZero);
        }
    }
}
