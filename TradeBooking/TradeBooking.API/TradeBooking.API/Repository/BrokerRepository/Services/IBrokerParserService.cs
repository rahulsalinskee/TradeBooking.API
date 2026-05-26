using TradeBooking.API.DTOs.ResponseDTOs;

namespace TradeBooking.API.Repository.BrokerRepository.Services
{
    public interface IBrokerParserService
    {
        public bool CanParse(string fileName);

        public Task<ResponseDto> ParseAsync(Stream fileStream);
    }
}
