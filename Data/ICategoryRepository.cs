using FinanceManager.Models;

namespace FinanceManager.Data
{
    public interface ICategoryRepository
    {
        public Category? GetById(int categoryId);
        public List<Category> GetAllCategories();
        public void Add(Category category);
    }
}