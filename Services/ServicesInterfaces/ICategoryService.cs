using FinanceManager.Data.DTO;
using FinanceManager.Models;

namespace FinanceManager.Services.ServicesInterfaces
{
    public interface ICategoryService
    {
        public List<CategoryDto> GetCategories();
        public CategoryDto GetCategory(int categoryId);
        public bool AddCategory(CreateCategoryDto categoryDto);
        //public bool DeleteCategory(int categoryId);
        public bool ChangeCategoryTitle(int categoryId, string newTitle);
        public bool ChangeCategoryLimit(int categoryId, decimal? newLimit);
    }
}