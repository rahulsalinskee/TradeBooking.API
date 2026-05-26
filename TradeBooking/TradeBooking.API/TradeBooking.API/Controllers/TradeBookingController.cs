using Microsoft.AspNetCore.Mvc;
using TradeBooking.API.DTOs.TradeDTOs;
using TradeBooking.API.Mapper;
using TradeBooking.API.Models;
using TradeBooking.API.Repository.EtlProcess.Services;
using TradeBooking.API.Repository.TradeRepository.Services;
using TradeBooking.API.ServerSideValidation;

namespace TradeBooking.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TradeBookingController : ControllerBase
    {
        private readonly ITradeService _tradeService;
        private readonly IEtlProcessorService _etlProcessorService;

        public TradeBookingController(ITradeService tradeService, IEtlProcessorService etlProcessorService)
        {
            this._tradeService = tradeService;
            this._etlProcessorService = etlProcessorService;
        }

        [HttpPost("/trade")]
        [ModelValidation]
        public async Task<IActionResult> BookTradeAsync([FromBody] TradeDto tradeDto)
        {
            if (string.IsNullOrWhiteSpace(tradeDto.TradeId))
            {
                return BadRequest("TradeId is required.");
            }

            var trade = tradeDto.ConvertTradeDtoToTradeExtension();
            var response = await _tradeService.AddAsync(trade: trade);

            if (response.IsSuccess)
            {
                return Ok(response);
            }

            return BadRequest(response);
        }

        [HttpPost("/trades")]
        [ModelValidation]
        public async Task<IActionResult> BookTradesAsync([FromBody] TradeDto[] tradeDtos)
        {
            if (tradeDtos is null || tradeDtos.Length == 0)
            {
                return BadRequest("Payload must contain at least one trade.");
            }

            var trades = tradeDtos.ConvertTradesDtoToTradesExtension().ToList();
            var response = await _tradeService.AddRangeAsync(trades: trades);

            if (response.IsSuccess)
            {
                return Ok(response);
            }

            return BadRequest(response);
        }

        [HttpGet("/trades/{tradeId}")]
        public async Task<IActionResult> GetTradeAsync(string tradeId)
        {
            var response = await _tradeService.GetByIdAsync(id: tradeId);

            if (response.Status == "Found")
            {
                return Ok(response);
            }

            return NotFound(response);
        }

        [HttpPost("/api/etl/extract-csv")]
        [ModelValidation]
        public async Task<IActionResult> ExtractCsvAsync(IFormFile file)
        {
            if (file is null || file.Length == 0)
            {
                return BadRequest("No file uploaded.");
            }

            try
            {
                var response = await _etlProcessorService.ProcessCsvFileAsync(file);

                if (response.Status == "Success" && response.Result is IEnumerable<Trade> internalTrades)
                {
                    /* Map the internal Trade domain models back out to TradeDtos for the API Response */
                    var tradeDtos = internalTrades.ConvertTradesToTradesDtoExtension().ToList();

                    /* The exercise requested an array/list of JSON objects as output */
                    return Ok(tradeDtos);
                }

                return BadRequest(response);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"An unexpected error occurred: {ex.Message}");
            }
        }
    }
}
