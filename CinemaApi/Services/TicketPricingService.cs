
using CinemaApi.Data;
using CinemaApi.DTOs;
using CinemaApi.Patterns.Strategy;
using Microsoft.EntityFrameworkCore;

namespace CinemaApi.Services
{
    public class TicketPricingService
    {
        private readonly CinemaDbContext _context;

        private readonly IReadOnlyDictionary<string, ITicketPricingStrategy>
            _strategies;

        public TicketPricingService(
            CinemaDbContext context,
            IEnumerable<ITicketPricingStrategy> strategies)
        {
            _context = context;

            _strategies = strategies.ToDictionary(
                strategy => strategy.Category,
                StringComparer.OrdinalIgnoreCase);
        }

        public async Task<List<TicketPriceResponse>?> GetPricesAsync(
            int sessionId)
        {
            // Find the requested cinema session.
            var session = await _context.Sessions
                .AsNoTracking()
                .FirstOrDefaultAsync(s => s.Id == sessionId);

            // A missing session will be handled as HTTP 404.
            if (session == null)
            {
                return null;
            }

            // Calculate prices using the registered strategies.
            var prices = new List<TicketPriceResponse>();

            foreach (var strategy in _strategies.Values)
            {
                prices.Add(new TicketPriceResponse
                {
                    Category = strategy.Category,
                    Price = strategy.CalculatePrice(session)
                });
            }

            return prices;
        }

        public int CalculatePrice(
            string category,
            CinemaApi.Models.Session session)
        {
            if (!_strategies.TryGetValue(category, out var strategy))
            {
                throw new ArgumentException(
                    $"Unknown ticket category: {category}");
            }

            return strategy.CalculatePrice(session);
        }
    }
}
