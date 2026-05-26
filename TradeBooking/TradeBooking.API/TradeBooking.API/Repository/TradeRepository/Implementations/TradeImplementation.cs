using System.Collections.Concurrent;
using TradeBooking.API.DTOs.ResponseDTOs;
using TradeBooking.API.Mapper;
using TradeBooking.API.Models;
using TradeBooking.API.Repository.TradeRepository.Services;

namespace TradeBooking.API.Repository.TradeRepository.Implementations
{
    public class TradeImplementation : ITradeService
    {
        /*
        * We built a in-memory "Mock" Database to store the data in computer's RAM while application is running.
        * When we POST to /trade, it saves the trade to this dictionary.
        * When we GET to /trades/{tradeId}, it retrieves the trade from this dictionary.
        * It is a thread-safe dictionary & It allows multiple threads to read and write simultaneously without requiring explicit locks.
        */
        private readonly ConcurrentDictionary<string, Trade> _tradeDatabase = new();

        public async Task<ResponseDto> AddAsync(Trade trade)
        {
            if (trade is null)
            {
                return new ResponseDto()
                {
                    Result = null,
                    Message = "Trade cannot be null.",
                    Status = "Error",
                    TradeId = string.Empty,
                    IsSuccess = false
                };
            }

            /* Add the trade to the in-memory database */
            this._tradeDatabase[trade.Id] = trade;

            return new ResponseDto()
            {
                Result = trade.ConvertTradeToTradeDtoExtension(),
                Message = "Trade added successfully.",
                Status = "Success",
                TradeId = trade.Id,
                IsSuccess = true
            };
        }

        /// <summary>
        /// Adds the range asynchronous.
        /// </summary>
        /// <param name="trades">The trades.</param>
        /// <returns></returns>
        public async Task<ResponseDto> AddRangeAsync(IEnumerable<Trade> trades)
        {
            /* If the trade list is empty */
            if (trades is null || !trades.Any())
            {
                return new ResponseDto()
                {
                    Result = null,
                    Message = "Trade list cannot be empty.",
                    Status = "Error",
                    TradeId = string.Empty,
                    IsSuccess = false
                };
            }

            int count = 0;

            /* If the trade list is not empty */
            foreach (var trade in trades)
            {
                if (!string.IsNullOrWhiteSpace(trade.Id))
                {
                    /* Add the trade to the in-memory database */
                    this._tradeDatabase[trade.Id] = trade;
                    count++;
                }
            }

            return new ResponseDto
            {
                Result = trades.ConvertTradesToTradesDtoExtension(),
                Status = "Success",
                Message = $"{count} trades successfully booked.",
                IsSuccess = true
            };
        }

        /// <summary>
        /// Gets the by identifier asynchronous.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <returns></returns>
        public async Task<ResponseDto> GetByIdAsync(string id)
        {
            if (this._tradeDatabase.TryGetValue(id, out var trade))
            {
                return new ResponseDto
                {
                    Result = trade.ConvertTradeToTradeDtoExtension(),
                    TradeId = id,
                    Status = "Found",
                    Message = "Trade retrieved successfully.",
                    IsSuccess = true
                };
            }

            return new ResponseDto()
            {
                TradeId = id,
                Status = "Not Found",
                Message = $"Trade with ID {id} not found.",
                IsSuccess = false
            };
        }
    }
}
