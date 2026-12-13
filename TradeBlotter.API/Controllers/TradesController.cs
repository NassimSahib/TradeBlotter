using Microsoft.AspNetCore.Mvc;
using TradeBlotter.API.DTOs;
using TradeBlotter.API.Services;


namespace TradeBlotter.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TradesController: ControllerBase
    {
        private readonly ITradeService _service;

        public TradesController(ITradeService service)
        {
            _service = service;
        }

        [HttpPost]
        public async Task<IActionResult> CreateTrade(CreateTradeRequest request)
        {

            try
            {
                var tradeCreated = await _service.CreateTrade(request);
                return Ok(tradeCreated);
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine(ex.Message);
                return BadRequest();
            }

        }
    }
}
