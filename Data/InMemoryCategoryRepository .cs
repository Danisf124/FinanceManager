using FinanceManager.Models;

namespace FinanceManager.Data
{
    public class InMemoryCategoryRepository : ICategoryRepository
    {
        private List<Category> _categories = new List<Category>();

        public List<Category> GetAllCategories() => _categories;

        public Category? GetById(int categoryId)
        {
            var category = _categories.FirstOrDefault(c => c.Id == categoryId);
            return category;
        }

        public void Add(Category category)
        {
            _categories.Add(category);
        }
    }
}