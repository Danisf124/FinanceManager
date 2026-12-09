using FinanceManager.Models;

namespace FinanceManager.Services
{
    public interface IUserService
    {
        public bool CreateUser(string name);
        public bool AddInvoice(int userId, Invoice invoice);
        public bool AddCategory(int userId, Category category);
    }
}