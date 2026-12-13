using TradeBlotter.API.DTOs;

namespace TradeBlotter.API.Services
{
    public interface ITradeService
    {
        Task<TradeResponse> CreateTrade(CreateTradeRequest request);
        
    }
}
