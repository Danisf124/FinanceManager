using FinanceManager.Models;

namespace FinanceManager.Data
{
    public interface ITransactionRepository
    {
        public Transaction? GetById(int transactionId);
        public List<Transaction> GetAllTransactions();
        public void Add(Transaction transaction);
    }
}