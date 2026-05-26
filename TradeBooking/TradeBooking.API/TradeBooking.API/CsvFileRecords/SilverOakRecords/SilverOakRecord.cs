using CsvHelper.Configuration.Attributes;

namespace TradeBooking.API.CsvFileRecords.SilverOakRecords
{
    public record SilverOakRecord
    {
        [Index(0)] 
        public string TradeDate { get; set; } = string.Empty;

        [Index(1)] 
        public string Product { get; set; } = string.Empty;

        [Index(4)] 
        public string Direction { get; set; } = string.Empty;

        [Index(5)] 
        public string Quantity { get; set; } = string.Empty;

        [Index(6)]
        public string Price { get; set; } = string.Empty;
    }
}
