using FinanceManager.Data.DTO;
using FinanceManager.Models;

namespace FinanceManager.Services.ServicesInterfaces
{
    public interface ICategoryService
    {
        public List<CategoryDto> GetCategories();
        public CategoryDto GetCategory(int categoryId);
        public bool AddCategory(CreateCategoryDto categoryDto);
        public bool Delete(int categoryId);
        public bool UpdateTitle(int categoryId, string title);
        public bool UpdateLimit(int categoryId, decimal? limit);
    }
}