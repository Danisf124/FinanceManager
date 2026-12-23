using FinanceManager.Models;
using FinanceManager.Data.RepositoryInterfaces;

namespace FinanceManager.Data
{
    public class InMemoryTransactionRepository : ITransactionRepository
    {
        private List<Transaction> _transactions = new List<Transaction>();

        public List<Transaction> GetAll() => _transactions;

        public Transaction? GetById(int transactionId)
        {
            var transaction = _transactions.FirstOrDefault(t => t.Id == transactionId);
            return transaction;
        }

        public void Add(Transaction transaction)
        {
            _transactions.Add(transaction);
        }

        public Category? GetCategory(int transactionId, List<Category> categories)
        {
            var transaction = GetById(transactionId);
            var category = categories.FirstOrDefault(c => c.Id == transaction.CategoryId);
            return category;
        }
        public Wallet? GetWallet(int transactionId, List<Wallet> wallets)
        {
            var transaction = GetById(transactionId);
            var wallet = wallets.FirstOrDefault(w => w.Id == transaction.WalletId);
            return wallet;
        }
    }
}