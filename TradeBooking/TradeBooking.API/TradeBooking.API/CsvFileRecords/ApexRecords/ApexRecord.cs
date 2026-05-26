namespace TradeBooking.API.CsvFileRecords.ApexRecords
{
    public record ApexRecord
    {
        public string FACCT { get; set; } = string.Empty;

        public string PRODCT { get; set; } = string.Empty;

        public decimal FQTY { get; set; }

        public decimal FPRICE { get; set; }

        public string FDATE { get; set; } = string.Empty;

        public string FTIME { get; set; } = string.Empty;

        public string FTRACE { get; set; } = string.Empty;
    }
}
