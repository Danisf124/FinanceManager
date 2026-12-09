using System.Reflection.Metadata;
using FinanceManager.Models;

namespace FinanceManager.Services
{
    public class CategoryService : ICategoryService
    {
        private List<Category> _categories = new List<Category>();
        private int _nextId = 1;
        
        public bool CreateCategory(string title, decimal? categoryLimit = null)
        {
            if(title != null)
            {
                if(categoryLimit != null)
                {
                    var LimitCategory = new Category
                    {
                        Id = _nextId++,
                        Title = title,
                        CategoryLimit = categoryLimit,
                        SpentAmount = 0.0m,
                        CategoryLimitStatus = Category.LimitStatus.WithinLimit
                    };
                    _categories.Add(LimitCategory);
                    return true;
                }

                var noLimitCategory = new Category
                {
                    Id = _nextId++,
                    Title = title,
                    CategoryLimit = categoryLimit,
                    SpentAmount = 0.0m,
                    CategoryLimitStatus = Category.LimitStatus.NoLimit
                };
                _categories.Add(noLimitCategory);
                return true;
            }
            else
                return false;
        }
        public bool DeleteCategory(int categoryId)
        {
            var category = _categories.FirstOrDefault(c => c.Id == categoryId);
            if(category != null)
            {
                _categories.Remove(category);
                return true;
            }
            else
                return false;
            
        }
        public bool ChangeCategoryTitle(int categoryId, string newTitle)
        {
            var category = _categories.FirstOrDefault(c => c.Id == categoryId);

            if(category != null)
            {
                category.Title = newTitle;
                return true;
            }
            else
                return false;
        }
        public bool ChangeCategoryLimit(int categoryId, decimal? newLimit)
        {
            var category = _categories.FirstOrDefault(c => c.Id == categoryId);

            if(category != null)
            {
                category.CategoryLimit = newLimit;
                return true;
            }
            else
                return false;
        }
    }   
}