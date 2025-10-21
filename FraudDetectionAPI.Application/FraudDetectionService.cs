using FraudDetectionAPI.Domain.Entities;
using FraudDetectionAPI.Domain.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FraudDetectionAPI.Application
{
    public class FraudDetectionService : IFraudDetector
    {
        public FraudResult Analyze(Transaction transaction)
        {
            double score = 0;

            // Rule 1: High amount
            if (transaction.Amount > 1000) score += 50;
            else if (transaction.Amount > 500) score += 20;

            // Rule 2: Unusual transaction time
            if (transaction.Timestamp.Hour < 6 || transaction.Timestamp.Hour > 22) score += 20;

            // Rule 3: Suspicious location (example: outside home country)
            if (transaction.Location != "UserHomeCountry") score += 30;

            string alert = score >= 70 ? "High Risk" : score >= 30 ? "Suspicious" : "Safe";

            return new FraudResult
            {
                FraudScore = Math.Min(100, score),
                Alert = alert
            };
        }
    }
}
