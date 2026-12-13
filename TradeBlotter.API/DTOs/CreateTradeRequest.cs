namespace TradeBlotter.API.DTOs
{
    public class CreateTradeRequest
    {
        public required string Reference { get; init; }
        public required string Instrument { get; init; }
        public required decimal Price { get; init; }
        public required int Quantity { get; init; }
        public required string Side { get; init; }
    }
}
