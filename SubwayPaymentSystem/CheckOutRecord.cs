using System;

namespace SubwayPaymentSystem
{
    public class CheckOutRecord
    {
        public string CardId { get; set; } = string.Empty;     // unique per user
        public string StationId { get; set; } = string.Empty;  // where they checked out
        public DateTime Timestamp { get; set; }                // when they checked out
    }
}
