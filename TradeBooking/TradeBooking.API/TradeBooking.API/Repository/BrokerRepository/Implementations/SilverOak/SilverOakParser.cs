using CsvHelper;
using CsvHelper.Configuration;
using System.Globalization;
using TradeBooking.API.CsvFileRecords.SilverOakRecords;
using TradeBooking.API.DTOs.ResponseDTOs;
using TradeBooking.API.Models;
using TradeBooking.API.Repository.BrokerRepository.Helpers;
using TradeBooking.API.Repository.BrokerRepository.Services;

namespace TradeBooking.API.Repository.BrokerRepository.Implementations.SilverOak
{
    public class SilverOakParser : IBrokerParserService
    {
        private const string BROKER_NAME = "SilverOak Commodities Group";

        /// <summary>
        /// Determines whether this instance can parse the specified file name.
        /// </summary>
        /// <param name="fileName">Name of the file.</param>
        /// <returns>
        ///   <c>true</c> if this instance can parse the specified file name; otherwise, <c>false</c>.
        /// </returns>
        public bool CanParse(string fileName)
        {
            /*
            *  This method takes a file name as input and returns true or false. 
            *  This is the "Strategy Pattern".
            *  It checks if the word "SilverOak" is anywhere in the file name, ignoring case sensitivity.
            */
            return fileName.Contains("SilverOak", StringComparison.OrdinalIgnoreCase);
        }

        /// <summary>
        /// This method takes a stream of the file as input and returns a list of trades.
        /// It uses CsvHelper to read the CSV data and map it to SilverOakDto objects.
        /// </summary>
        /// <param name="fileStream">The file stream.</param>
        /// <returns></returns>
        public async Task<ResponseDto> ParseAsync(Stream fileStream)
        {
            /* 
            *  Csv Configuration: This is to set the rules for reading the CSV files.
            *  CultureInfo.InvariantCulture: Tells the parser to use standard, universally understood formats for numbers and dates (Example: 12.50 instead of 12,50)
            *  Ignoring the local settings of the server/system it is running on.
            */
            var config = new CsvConfiguration(CultureInfo.InvariantCulture) 
            {
                /* 
                *  Tells the parser that the very first line of the CSV contains column names [Not actual trade data]. 
                *  So it should skip it while creating records. 
                */
                HasHeaderRecord = true,
                HeaderValidated = null,
                MissingFieldFound = null,
                /* This strips out invisible characters/BOMs and ignores case when matching headers */
                PrepareHeaderForMatch = args => args.Header.Trim().ToLower()
            };

            /* It translates the raw bytes of the fileStream into readable text */
            using var reader = new StreamReader(fileStream);

            /* 
            *  It takes those text and applies the CSV rules (commas, quotes, rows) based on the configuration
            *  It also ensures that once this method finishes running, the memory used by the reader and the stream is instantly freed up (disposed) to prevent memory leaks.
            */
            using var csvFileReader = new CsvReader(reader, config);

            /* It initializes a new list of trades and creates an empty bucket (list) in memory to hold all the finalized Trade models we are about to create. */

            var trades = new List<Trade>();

            /* 
            *  It reads the CSV data and maps it to SilverOakDto objects.
            *  It reads the CSV file line by line, looks at SilverOakDto, matches the column headers, and creates a DTO object for that row
            */
            await foreach (var record in csvFileReader.GetRecordsAsync<SilverOakRecord>())
            {
                trades.Add(new Trade
                {
                    Id = Guid.NewGuid().ToString(),
                    BrokerName = BROKER_NAME,
                    AccountNumber = "Unknown",
                    CommodityProduct = record.Product,
                    TradeDirection = record.Direction,
                    /* 
                    *  Utilizing the centralized BrokerParsingHelpers to safely convert raw CSV strings into strongly typed decimals and dates. 
                    *  This prevents CsvHelper from throwing TypeConversionExceptions.
                    */
                    TradeQuantity = BrokerParsingHelpers.ParseDecimalSafe(record.Quantity),
                    ExecutionPrice = BrokerParsingHelpers.ParseDecimalSafe(record.Price),
                    ExecutionTime = BrokerParsingHelpers.ParseDateTimeSafe(record.TradeDate)
                });
            }

            /* It returns the list of trades */
            return new ResponseDto()
            {
                Result = trades,
                Status = "Success",
                IsSuccess = true,
                Message = $"Successfully parsed {trades.Count} trades."
            };
        }
    }
}