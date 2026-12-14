using TradeBlotter.API.Models;

namespace TradeBlotter.API.DTOs
{
    public class TradeResponse
    {
        public required int Id { get; init; }
        public required string State { get; init; }
    }
}