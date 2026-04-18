using System;

namespace work5.Models
{
    public class Transaction
    {
        public DateTime Time { get; set; }
        public string AccountNumber { get; set; }
        public string Type { get; set; }
        public decimal Amount { get; set; }
        public decimal Fee { get; set; }
        public decimal BalanceAfter { get; set; }
    }
}
