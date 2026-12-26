using FinanceManager.Models;

namespace FinanceManager.Data.RepositoryInterfaces
{
    public interface ICategoryRepository
    {
        public Category? GetById(int categoryId);
        public List<Category> GetAll();
        public void Add(Category category);
        public Wallet GetWallet(int categoryId, List<Wallet> wallets);
        public List<Transaction> GetTransactions(int categoryId);
        public void Delete(Category category);
    }
}