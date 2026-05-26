using TradeBooking.API.DTOs.ResponseDTOs;
using TradeBooking.API.Models;

namespace TradeBooking.API.Repository.TradeRepository.Services
{
    public interface ITradeService
    {
        public Task<ResponseDto> AddAsync(Trade trade);

        public Task<ResponseDto> AddRangeAsync(IEnumerable<Trade> trades);

        public  Task<ResponseDto> GetByIdAsync(string id);
    }
}
