using FinanceManager.Models;
using FinanceManager.Data.RepositoryInterfaces;

namespace FinanceManager.Data
{
    public class InMemoryCategoryRepository : ICategoryRepository
    {
        private List<Category> _categories = new List<Category>();

        public List<Category> GetAll() => _categories;

        public Category? GetById(int categoryId)
        {
            var category = _categories.FirstOrDefault(c => c.Id == categoryId);
            return category;
        }

        public void Add(Category category)
        {
            _categories.Add(category);
        }

        public Wallet? GetWallet(int categoryId, List<Wallet> wallets)
        {
            var category = GetById(categoryId);
            var wallet = wallets.FirstOrDefault(w => w.Id == category.WalletId);
            return wallet;
        }

        public List<Transaction> GetTransactions(int categoryId)
        {
            var category = GetById(categoryId);
            return category.Transactions;
        }

        public void Delete(Category category)
        {
            _categories.Remove(category);
        }
    }
}