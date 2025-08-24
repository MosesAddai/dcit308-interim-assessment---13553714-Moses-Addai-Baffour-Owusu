using System;

namespace SubwayPaymentSystem
{
    public class CheckInRecord
    {
        public string CardId { get; set; } = string.Empty;     // unique per user
        public string StationId { get; set; } = string.Empty;  // where they checked in
        public DateTime Timestamp { get; set; }                // when they checked in
    }
}
