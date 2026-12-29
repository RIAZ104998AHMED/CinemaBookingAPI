
using CinemaApi.Models;

namespace CinemaApi.Patterns.Strategy
{
    public class StudentPricingStrategy : ITicketPricingStrategy
    {
        public string Category => "Student";

        public int CalculatePrice(Session session)
        {
            // Student discount applies only before 17:00.
            if (session.StartTime.TimeOfDay < TimeSpan.FromHours(17))
            {
                decimal discountedPrice = session.BasePrice * 0.70m;

                return (int)Math.Round(
                    discountedPrice,
                    0,
                    MidpointRounding.AwayFromZero);
            }

            // At 17:00 or later, the adult price applies.
            return session.BasePrice;
        }
    }
}
