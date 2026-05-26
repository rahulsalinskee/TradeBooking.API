namespace TradeBooking.API.DTOs.TradeDTOs
{
    public class TradeDto
    {
        /// <summary>
        /// Gets or sets the trade identifier.
        /// </summary>
        /// <value>
        /// The trade identifier.
        /// </value>
        public string TradeId { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the broker name.
        /// </summary>
        /// <value>
        /// The broker name.
        /// </value>
        public string Broker { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the account number.
        /// </summary>
        /// <value>
        /// The account number.
        /// </value>
        public string Account { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the product.
        /// </summary>
        /// <value>
        /// The product.
        /// </value>
        public string Product { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the direction.
        /// </summary>
        /// <value>
        /// The direction.
        /// </value>
        public string Direction { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the quantity.
        /// </summary>
        /// <value>
        /// The quantity.
        /// </value>
        public decimal Quantity { get; set; }

        /// <summary>
        /// Gets or sets the price.
        /// </summary>
        /// <value>
        /// The price.
        /// </value>
        public decimal Price { get; set; }

        /// <summary>
        /// Gets or sets the trade date.
        /// </summary>
        /// <value>
        /// The trade date.
        /// </value>
        public DateTime TradeDate { get; set; }
    }
}
