using TradeBooking.API.DTOs.TradeDTOs;
using TradeBooking.API.Models;

namespace TradeBooking.API.Mapper
{
    /// <summary>
    /// Trade Mapping Extensions
    /// It contains extension methods to convert between Trade and TradeDto objects, as well as collections of these objects.
    /// </summary>
    public static class TradeMappingExtensions
    {
        #region Convert Trade To Trade Dto Extension
        /// <summary>
        /// Converts the trade to trade dto extension.
        /// </summary>
        /// <param name="trade">The trade.</param>
        /// <returns></returns>
        public static TradeDto ConvertTradeToTradeDtoExtension(this Trade trade)
        {
            return new TradeDto()
            {
                TradeId = trade.Id,
                Broker = trade.BrokerName,
                Account = trade.AccountNumber,
                Product = trade.CommodityProduct,
                Direction = trade.TradeDirection,
                Quantity = trade.TradeQuantity,
                Price = trade.ExecutionPrice,
                TradeDate = trade.ExecutionTime
            };
        }

        /// <summary>
        /// Converts the trades (Collection) to trade dto (Collection) extension.
        /// </summary>
        /// <param name="trades">The trades.</param>
        /// <returns></returns>
        public static IEnumerable<TradeDto> ConvertTradesToTradesDtoExtension(this IEnumerable<Trade> trades)
        {
            return trades?.Select(trade => trade.ConvertTradeToTradeDtoExtension()) ?? Enumerable.Empty<TradeDto>();
        }
        #endregion

        #region Convert Trade Dto To Trade Extension
        /// <summary>
        /// Converts the trade dto to trade extension.
        /// </summary>
        /// <param name="tradeDto">The trade dto.</param>
        /// <returns></returns>
        public static Trade ConvertTradeDtoToTradeExtension(this TradeDto tradeDto)
        {
            return new Trade()
            {
                Id = tradeDto.TradeId,
                BrokerName = tradeDto.Broker,
                AccountNumber = tradeDto.Account,
                CommodityProduct = tradeDto.Product,
                TradeDirection = tradeDto.Direction,
                TradeQuantity = tradeDto.Quantity,
                ExecutionPrice = tradeDto.Price,
                ExecutionTime = tradeDto.TradeDate
            };
        }

        /// <summary>
        /// Converts the trade dtos (Collection) to trade (Collection) extension.
        /// </summary>
        /// <param name="tradeDtos">The trade dtos.</param>
        /// <returns></returns>
        public static IEnumerable<Trade> ConvertTradesDtoToTradesExtension(this IEnumerable<TradeDto> tradesDto)
        {
            return tradesDto?.Select(tradeDto => tradeDto.ConvertTradeDtoToTradeExtension()) ?? Enumerable.Empty<Trade>();
        }
        #endregion
    }
}