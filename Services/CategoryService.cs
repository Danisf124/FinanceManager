using FinanceManager.Data;
using FinanceManager.Models;

namespace FinanceManager.Services
{
    public class CategoryService : ICategoryService
    {
        private List<Category> _categories = new List<Category>();

        private IInvoiceRepository _invoices;

        public CategoryService(IInvoiceRepository invoiceRepository)
        {
            _invoices = invoiceRepository;
        }

        public List<Category> GetCategories() => _categories;

        public Category GetCategory(int categoryId)
        {
            var category = _categories.FirstOrDefault(c => c.Id == categoryId);
            if(category == null)
                return null;
            return category;
        }
        
        public bool AddCategory(Category category)
        {
            if(category == null)
                return false;

            _categories.Add(category);

            var invoice = _invoices.GetById(category.InvoiceId);
            if(invoice == null)
                return false;
            
            invoice.Categories.Add(category);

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