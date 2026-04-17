using System;

namespace APUPrintingServiceApplication.Model
{
    internal class Request
    {
        public int RequestId { get; set; } // Auto-generated primary key
        public string UserId { get; set; } // Foreign key referencing User
        public int ServiceId { get; set; } // Foreign key referencing Service
        public int Quantity { get; set; }
        public bool Urgent { get; set; }
        public string Status { get; set; }
        public decimal TotalCost { get; set; }
        public DateTime RequestDate { get; set; }
        public DateTime? CompletionDate { get; set; }
    }
}
