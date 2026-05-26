using TradeBooking.API.DTOs.ResponseDTOs;
using TradeBooking.API.Repository.BrokerRepository.Services;
using TradeBooking.API.Repository.EtlProcess.Services;

namespace TradeBooking.API.Repository.EtlProcess.Implementations
{
    public class EtlProcessorImplementation : IEtlProcessorService
    {
        /* 
        *  Declares a variable that can only be used inside this class (private) and can only be set once when the class is first created.
        *  This is a collection (like a list) of every parser we registered in the middleware code
        *  Since both the CSV files - ApexParser and SilverOakParser implement IBrokerParserService, they will both automatically be placed into this list.
        */
        private readonly IEnumerable<IBrokerParserService> _parsers;

        public EtlProcessorImplementation(IEnumerable<IBrokerParserService> parsers)
        {
            _parsers = parsers;
        }

        /// <summary>
        /// Processes the CSV file asynchronous.
        /// </summary>
        /// <param name="file">Represents a file that has been uploaded over HTTP (e.g., from an API request or a web form)</param>
        /// <returns></returns>
        public async Task<ResponseDto> ProcessCsvFileAsync(IFormFile file)
        {
            /* 
            *  It loops through the list and asks each parser for file.FileName. 
            */
            var parser = _parsers.FirstOrDefault(parser => parser.CanParse(file.FileName));

            /*
            *  Safety Check: If no parser in the system claimed they could read this file (meaning parser is null)
            *  Then the method stops here and returns an Error response back to the Controller.
            */
            if (parser is null)
            {
                return new ResponseDto() 
                {
                    Result = null,
                    Status = "Error",
                    IsSuccess = false,
                    Message = $"No parser configured for filename: {file.FileName}" 
                };
            }

            /* 
            *  File Open Read Stream: Opens the uploaded file so its raw bytes can be read.
            */
            using var stream = file.OpenReadStream();
            return await parser.ParseAsync(stream);
        }
    }
}
