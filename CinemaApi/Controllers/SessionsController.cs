
using CinemaApi.DTOs;
using CinemaApi.Services;
using Microsoft.AspNetCore.Mvc;

namespace CinemaApi.Controllers
{
    [ApiController]
    [Route("api/sessions")]
    public class SessionsController : ControllerBase
    {
        private readonly TicketPricingService _pricingService;

        public SessionsController(
            TicketPricingService pricingService)
        {
            _pricingService = pricingService;
        }

        //Return ticket prices for every category.
        [HttpGet("{id:int}/prices")]
        [ProducesResponseType(
            typeof(List<TicketPriceResponse>),
            StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetPrices(int id)
        {
            var prices = await _pricingService.GetPricesAsync(id);

            if (prices == null)
            {
                return NotFound(new
                {
                    error = $"Session {id} not found"
                });
            }

            return Ok(prices);
        }
    }
}
