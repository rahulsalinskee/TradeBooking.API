namespace TradeBooking.API.DTOs.ResponseDTOs
{
    public class ResponseDto
    {
        /* Need to remove this line of code */
        //public TradeDto? TradeDetails { get; set; }

        /// <summary>
        /// Gets or sets the response result.
        /// </summary>
        /// <value>
        /// The result.
        /// </value>
        public object? Result { get; set; }

        /// <summary>
        /// Gets or sets the trade identifier.
        /// </summary>
        /// <value>
        /// The trade identifier.
        /// </value>
        public string TradeId { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the response status.
        /// </summary>
        /// <value>
        /// The status.
        /// </value>
        public string Status { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the response message.
        /// </summary>
        /// <value>
        /// The message.
        /// </value>
        public string Message { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets a value indicating whether this instance is success.
        /// </summary>
        /// <value>
        ///   <c>true</c> if this instance is success; otherwise, <c>false</c>.
        /// </value>
        public bool IsSuccess { get; set; } = default;
    }
}
