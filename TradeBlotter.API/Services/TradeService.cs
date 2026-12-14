using TradeBlotter.API.Data;
using TradeBlotter.API.Models;
using TradeBlotter.API.DTOs;
using Microsoft.AspNetCore.Mvc;

namespace TradeBlotter.API.Services
{
    public class TradeService: ITradeService
    {
        private readonly TradeDbContext _dbContext;

        public TradeService(TradeDbContext context)
        {
            _dbContext = context;
        }

        public async Task<TradeResponse> CreateTrade(CreateTradeRequest request)
        {
            if (request == null)
            {
                throw new ArgumentNullException(nameof(request), "The request is null");
            }
            if (string.IsNullOrWhiteSpace(request.Reference))
            {
                throw new ArgumentException("The Reference is mandatory", nameof(request.Reference));
            }

            if (string.IsNullOrWhiteSpace(request.Instrument))
            {
                throw new ArgumentException("The Instrument is mandatory", nameof(request.Instrument));
            }

            if (string.IsNullOrWhiteSpace(request.Side))
            {
                throw new ArgumentException("The Side is mandatory", nameof(request.Side));
            }

            Side side;

            if (string.Equals(request.Side, "buy", StringComparison.OrdinalIgnoreCase))
                {
                side = Side.Buy;
            } else if (string.Equals(request.Side,"sell", StringComparison.OrdinalIgnoreCase))
            {
                side = Side.Sell;
            }
            else
            {
                throw new ArgumentException("The Side argument must be buy or sell", nameof(request.Side));
            }

            if (request.Quantity <= 0)
                {
                throw new ArgumentException("The quantity must be greater than 0", nameof(request.Quantity));
            }

            if (request.Price <= 0.0m)
            {
                throw new ArgumentException("The Price must be positive", nameof(request.Price));
            }

            
            var tradeToCreate = new Trade
            {
                Instrument = request.Instrument,
                Reference = request.Reference,

                Price = request.Price,
                Quantity = request.Quantity,
                Side = side,
                Date = DateTime.UtcNow,
                State = State.Active

            };

            _dbContext.Trades.Add(tradeToCreate);

            await _dbContext.SaveChangesAsync();

            TradeResponse response = new TradeResponse
            {
                Id = tradeToCreate.Id,
                State = tradeToCreate.State.ToString()
            };

            return response;
        }

        public async Task<TradeDetailsResponse?> GetTrade(int id)
        {
            if (id <= 0)
            {
                throw new ArgumentException("The Id must be positive", nameof(id));
            }

            var trade = await _dbContext.Trades.FindAsync(id);

            if (trade == null)
            {
                return null;
            }

            var tradeDetailsResponse = new TradeDetailsResponse
            {
                Id = trade.Id,
                Reference = trade.Reference,
                Instrument = trade.Instrument,
                Price = trade.Price,
                Quantity = trade.Quantity,
                Side = trade.Side.ToString(),
                Date = DateTime.SpecifyKind(trade.Date, DateTimeKind.Utc),
                State = trade.State.ToString()
            };

            return tradeDetailsResponse;
           
        }

        public async Task<TradeResponse?> CancelTrade(int id)
        {
            if (id <= 0)
            {
                throw new ArgumentException("The Id muste be positive", nameof(id));
            }

            var tradeToCancel = await _dbContext.Trades.FindAsync(id);

            if (tradeToCancel == null)
            {
                return null;
            }
            if (tradeToCancel.State == State.Active)
            {
                tradeToCancel.State = State.Cancelled;
            }

            await _dbContext.SaveChangesAsync();

            var tradeResponse = new TradeResponse
            {
                Id = tradeToCancel.Id,
                State = tradeToCancel.State.ToString()
            };

            return tradeResponse;

        }
    }
}
