using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FraudDetectionAPI.Domain.Entities
{
    public class Transaction
    {
        public string UserId { get; set; } = string.Empty;
        public double Amount { get; set; }
        public DateTime Timestamp { get; set; } = DateTime.UtcNow;
        public string Location { get; set; } = string.Empty;
    }
}
