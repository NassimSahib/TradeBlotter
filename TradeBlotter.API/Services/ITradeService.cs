using TradeBlotter.API.DTOs;

namespace TradeBlotter.API.Services
{
    public interface ITradeService
    {
        Task<TradeResponse> CreateTrade(CreateTradeRequest request);

        Task<TradeDetailsResponse?> GetTrade(int id);

        Task<TradeResponse?> CancelTrade(int id);

        Task<List<TradeDetailsResponse>> GetTrades(int page);

    }
}
