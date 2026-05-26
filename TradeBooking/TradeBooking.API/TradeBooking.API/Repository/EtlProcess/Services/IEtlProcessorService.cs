using TradeBooking.API.DTOs.ResponseDTOs;

namespace TradeBooking.API.Repository.EtlProcess.Services
{
    /// <summary>
    /// Interface for EtlProcessor
    /// E : Extract the data from the CSV file (using IBrokerParserService)
    /// Reading the raw data out of the CSV files which is uploaded.
    /// 
    /// T : Transform the data into Trade objects (using ITradeService). 
    /// Converting those raw CSV rows into proper C# Trade objects, generating missing TradeIds and fixing dirty data (like the "28:30:00" time)
    /// 
    /// L : Load the data into the system
    /// Handing that clean data over to the Controller so that it can be converted into JSON and loaded into the Trade Booking API.
    /// </summary>
    public interface IEtlProcessorService
    {
        public Task<ResponseDto> ProcessCsvFileAsync(IFormFile file);
    }
}
