using FinanceManager.Data;
using FinanceManager.Models;

namespace FinanceManager.Services
{
    public class CategoryService : ICategoryService
    {

        private DateTime _periodStart = CurrentMonthStart();

        private IWalletRepository _wallets;
        private ICategoryRepository _categories;
        private ITransactionRepository _transactions;

        public CategoryService(IWalletRepository walletRepository, ICategoryRepository categories, ITransactionRepository transactions )
        {
            _wallets = walletRepository;
            _categories = categories;
            _transactions = transactions;
        }

        public List<CategoryDto> GetCategories()
        {
            
            var categoriesDto = new List<CategoryDto>();
            foreach(var category in _categories.GetAllCategories())
            {
                MountCategoryClear(category.Id);
                categoriesDto.Add(new CategoryDto
                (
                    category.Title,
                    category.CategoryLimit,
                    category.SpentAmount,
                    category.RemainingAmount,
                    category.ExceededByAmount,
                    category.UsagePercentage,
                    category.CategoryLimitStatus.ToString(),
                    GetCategoryTransactions(category.Id)
                ));
            }
            return categoriesDto;
        }

        public CategoryDto GetCategory(int categoryId)
        {
            var category = _categories.GetById(categoryId);
            if(category == null)
                return null;

            MountCategoryClear(category.Id);
                
            return new CategoryDto
                (
                    category.Title,
                    category.CategoryLimit,
                    category.SpentAmount,
                    category.RemainingAmount,
                    category.ExceededByAmount,
                    category.UsagePercentage,
                    category.CategoryLimitStatus.ToString(),
                    GetCategoryTransactions(categoryId)
                );
        }
        
        public bool AddCategory(CreateCategoryDto categoryDto)
        {
            if(categoryDto == null)
                return false;
            var status = categoryDto.CategoryLimit.HasValue
            ? Category.LimitStatus.WithinLimit
            : Category.LimitStatus.NoLimit;
           
            var category = new Category
            {
                Id = categoryDto.Id,
                WalletId = categoryDto.WalletId,
                Title = categoryDto.Title.Trim(),
                CategoryLimit = categoryDto.CategoryLimit,
                SpentAmount = 0.0m,
                CategoryLimitStatus = status
            }; 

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

        public bool MountCategoryClear(int categoryId)
        {
            var category = _categories.GetById(categoryId);
            if(category == null)
                return false;
            var currentStart = CurrentMonthStart();
            if (currentStart > _periodStart)
            {
                category.SpentAmount = 0.0m;
                category.RemainingAmount = null;
                category.ExceededByAmount = null;
                category.UsagePercentage = null;
                category.CategoryTransactions.Clear();
                _periodStart = currentStart;
                return true;
            }
            else
            {
                Console.WriteLine("Mount don't pass");
                return false;
            }

        }

        private static DateTime CurrentMonthStart()
        {
            var now = DateTime.UtcNow;
            return new DateTime(now.Year, now.Month, 1, 0, 0, 0, DateTimeKind.Utc);
        }
        
        private List<TransactionDto> GetCategoryTransactions(int categoryId) =>
        _transactions.GetAllTransactions()
        .Where(t => t.CategoryId == categoryId)
        .Select(t => t.ToDto())
        .ToList();

    }   
}