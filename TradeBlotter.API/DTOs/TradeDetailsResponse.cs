using TradeBlotter.API.Models;

namespace TradeBlotter.API.DTOs
{
    public class TradeDetailsResponse
    {
        public required int Id { get; init; }
        public required string Reference { get; init; }
        public required string Instrument { get; init; }
        public required decimal Price { get; init; }
        public required int Quantity { get; init; }
        public required string Side { get; init; }
        public required DateTime Date { get; init; }
        public required string State { get; init; }
    }
}
