using FinanceManager.Models;

namespace FinanceManager.Data
{
    public class InMemoryTransactionRepository : ITransactionRepository
    {
        private List<Transaction> _transactions = new List<Transaction>();

        public List<Transaction> GetAllTransactions() => _transactions;

        public Transaction? GetById(int transactionId)
        {
            var transaction = _transactions.FirstOrDefault(t => t.Id == transactionId);
            return transaction;
        }

        public void Add(Transaction transaction)
        {
            _transactions.Add(transaction);
        }
    }
}