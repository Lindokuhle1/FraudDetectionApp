using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Transactions;

namespace FraudDetectionAPI.Infrastructure
{
    public class InMemoryTransactionStore
    {
        private readonly List<Transaction> _transactions = new();
        public void Add(Transaction tx) => _transactions.Add(tx);
        public IEnumerable<Transaction> GetAll() => _transactions;
    }
}
