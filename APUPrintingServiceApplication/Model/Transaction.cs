using System;

namespace APUPrintingServiceApplication.Model
{
    internal class Transaction
    {
        public int TransactionId { get; set; }
        public int RequestId { get; set; }
        public string PaymentStatus { get; set; }
        public DateTime? PaymentDate { get; set; }
    }
}