namespace TradeBooking.API.Models
{
    public class Trade
    {
        /// <summary>
        /// Gets or sets the identifier.
        /// </summary>
        /// <value>
        /// The identifier.
        /// </value>
        public string Id { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the broker name.
        /// </summary>
        /// <value>
        /// The broker name.
        /// </value>
        public string BrokerName { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the account number.
        /// </summary>
        /// <value>
        /// The account number.
        /// </value>
        public string AccountNumber { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the commodity product.
        /// </summary>
        /// <value>
        /// The commodity product.
        /// </value>
        public string CommodityProduct { get; set; } = string.Empty;
        
        /// <summary>
        /// Gets or sets the trade direction.
        /// </summary>
        /// <value>
        /// The trade direction.
        /// </value>
        public string TradeDirection { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the trade quantity.
        /// </summary>
        /// <value>
        /// The trade quantity.
        /// </value>
        public decimal TradeQuantity { get; set; }

        /// <summary>
        /// Gets or sets the execution price.
        /// </summary>
        /// <value>
        /// The execution price.
        /// </value>
        public decimal ExecutionPrice { get; set; }

        /// <summary>
        /// Gets or sets the execution time.
        /// </summary>
        /// <value>
        /// The execution time.
        /// </value>
        public DateTime ExecutionTime { get; set; }

        /// <summary>
        /// Gets or sets the created at timestamp.
        /// </summary>
        /// <value>
        /// The created at timestamp.
        /// </value>
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
