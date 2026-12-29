
using CinemaApi.Models;

namespace CinemaApi.Patterns.Strategy
{
    public class ChildPricingStrategy : ITicketPricingStrategy
    {
        public string Category => "Child";

        public int CalculatePrice(Session session)
        {
            decimal childPrice = session.BasePrice * 0.50m;

            return (int)Math.Round(
                childPrice,
                0,
                MidpointRounding.AwayFromZero);
        }
    }
}
