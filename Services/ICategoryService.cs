
namespace FinanceManager.Services
{
    public interface ICategoryService
    {
        public bool CreateCategory(string title, decimal? categoryLimit);
        public bool DeleteCategory(int categoryId);
        public bool ChangeCategoryTitle(int categoryId, string newTitle);
        public bool ChangeCategoryLimit(int categoryId, decimal? newLimit);
    }
}