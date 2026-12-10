using FinanceManager.Data;
using FinanceManager.Models;

namespace FinanceManager.Services
{
    public class CategoryService : ICategoryService
    {

        private IWalletRepository _wallets;
        private ICategoryRepository _categories;

        public CategoryService(IWalletRepository walletRepository, ICategoryRepository categories)
        {
            _wallets = walletRepository;
            _categories = categories;
        }

        public List<Category> GetCategories() => _categories.GetAllCategories();

        public Category GetCategory(int categoryId)
        {
            var category = _categories.GetById(categoryId);
            if(category == null)
                return null;
            return category;
        }
        
        public bool AddCategory(Category category)
        {
            if(category == null)
                return false;

            _categories.Add(category);

            var wallet = _wallets.GetById(category.WalletId);
            if(wallet == null)
                return false;
            
            wallet.Categories.Add(category);

            return true;
            
        }
        /*public bool DeleteCategory(int categoryId)
        {
            var category = _categories.GetById(categoryId);
            if(category != null)
            {
                _categories.Remove(category);
                return true;
            }
            else
                return false;
            
        }*/
        public bool ChangeCategoryTitle(int categoryId, string newTitle)
        {
            var category = _categories.GetById(categoryId);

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
            var category = _categories.GetById(categoryId);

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