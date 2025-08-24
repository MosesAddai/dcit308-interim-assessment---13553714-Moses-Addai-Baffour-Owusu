using System;

namespace SubwayPaymentSystem
{
    public class Transaction
    {
        public string TransactionId { get; set; } = string.Empty;   // unique ID for the transaction
        public string MaskedCard { get; set; } = string.Empty;      // card number in masked form (****1234)
        public decimal Amount { get; set; }                         // fare charged
        public DateTime Timestamp { get; set; }                     // when the payment happened
        public string StationId { get; set; } = string.Empty;       // station where payment happened
        public string DeviceId { get; set; } = string.Empty;        // which gate/device was used
    }
}
