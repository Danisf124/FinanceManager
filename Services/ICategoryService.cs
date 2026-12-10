
using FinanceManager.Models;

namespace FinanceManager.Services
{
    public interface ICategoryService
    {
        public List<Category> GetCategories();
        public Category GetCategory(int categoryId);
        public bool AddCategory(Category category);
        //public bool DeleteCategory(int categoryId);
        public bool ChangeCategoryTitle(int categoryId, string newTitle);
        public bool ChangeCategoryLimit(int categoryId, decimal? newLimit);
    }
}