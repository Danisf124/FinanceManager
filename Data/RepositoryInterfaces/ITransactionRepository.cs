using FinanceManager.Models;

namespace FinanceManager.Data
{
    public interface ITransactionRepository
    {
        public Transaction? GetById(int transactionId);
        public List<Transaction> GetAll();
        public void Add(Transaction transaction);
        public Category? GetCategory(int transactionId, List<Category> categories);
        public Wallet? GetWallet(int transactionId, List<Wallet> wallets);
    }
}