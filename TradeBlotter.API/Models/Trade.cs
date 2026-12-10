using System.Diagnostics.CodeAnalysis;

namespace TradeBlotter.API.Models
{
    public class Trade
    {
        public int Id { get; set; }
        public required string Instrument { get; set; }
        public required string Reference { get; set; }
        public required decimal Price { get; set; }
        public required int Quantity { get; set; }
        public required Side Side { get; set; }
        public required DateTime Date { get; set; }
        public required State State { get; set; }

    }
}
