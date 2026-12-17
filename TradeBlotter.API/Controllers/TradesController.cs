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
        [ProducesResponseType(typeof(TradeResponse), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> CreateTrade(CreateTradeRequest request)
        {

            try
            {
                var tradeCreated = await _service.CreateTrade(request);
                return CreatedAtAction(
                    nameof(GetTrade),
                    new { id = tradeCreated.Id },
                    tradeCreated);
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine(ex.Message);
                return BadRequest();
            }

        }

        [HttpGet("{id:int}")]
        [ProducesResponseType(typeof(TradeDetailsResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> GetTrade(int id)
        {
            try
            {
                var trade = await _service.GetTrade(id);
                if (trade == null)
                {
                    return NotFound();
                }
                return Ok(trade);
            }
            catch (ArgumentException ex)
            {

                Console.WriteLine(ex.Message);
                return BadRequest();
            }
            
        }

        [HttpDelete("{id:int}/cancel")]
        [ProducesResponseType(typeof(TradeResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]

        public async Task<IActionResult> CancelTrade(int id)
        {
            try
            {
                var tradeToCancel = await _service.CancelTrade(id);
                if (tradeToCancel == null)
                {
                    return NotFound();
                }
                return Ok(tradeToCancel);
                    
            } catch (ArgumentException ex)
            {
                Console.WriteLine(ex.Message);
                return BadRequest();
            }
        }

        [HttpGet]
        [ProducesResponseType(typeof(List<TradeDetailsResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> GetTrades([FromQuery] int page = 1)
        {
            try
            {
                var pagedTrades = await _service.GetTrades(page);
                return Ok(pagedTrades);
            } 
            catch (ArgumentException ex)
            {
                Console.WriteLine(ex);
                return BadRequest();
            }
        }
    }
}
