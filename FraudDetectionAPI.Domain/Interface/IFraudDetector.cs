using FraudDetectionAPI.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FraudDetectionAPI.Domain.Interface
{
    public interface IFraudDetector
    {
        FraudResult Analyze(Transaction transaction);
    }
}
