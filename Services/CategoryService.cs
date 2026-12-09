using FinanceManager.Data;
using FinanceManager.Models;

namespace FinanceManager.Services
{
    public class CategoryService : ICategoryService
    {
        private List<Category> _categories = new List<Category>();
        private UserListHolder _userList = new UserListHolder(); 
        private int _nextId = 1;
        
        public bool CreateCategory(string title, int userId ,decimal? categoryLimit = null)
        {
           
            if (string.IsNullOrWhiteSpace(title))
            {
                return false;
            }

            var status = categoryLimit.HasValue
                ? Category.LimitStatus.WithinLimit
                : Category.LimitStatus.NoLimit;

            var category = new Category
            {
                Id = _nextId++,
                UserId = userId,
                Title = title.Trim(),
                CategoryLimit = categoryLimit,
                SpentAmount = 0.0m,
                CategoryLimitStatus = status
            };

            _categories.Add(category);

            var user = _userList.Users.FirstOrDefault(u => u.Id == userId);
            if(user == null)
                return false;
            
            user.Categories.Add(category);

            return true;
            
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