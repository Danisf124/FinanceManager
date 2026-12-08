using System.ComponentModel;
using FinanceManager.Models;

namespace FinanceManager.Services
{
    public class UserService : IUserService
    {
        private List<User> _users = new List<User>();

        public bool AddUser(string name)
        {
            if(name != null)
            {
                var user = new User
                {
                    Name = name
                };
                _users.Add(user);
                
                return true;
            }
            else
                return false;
        }

        public bool AddInvoice(int userId, Invoice invoice)
        {
            var user = _users.FirstOrDefault(u => u.Id == userId);

            if(user != null)
            {
                user.invoices.Add(invoice);
                return true;
            }
            else
            {
                return false;
            }
        }

        public bool AddCategory(int userId, Category category)
        {
            var user = _users.FirstOrDefault(u => u.Id == userId);

            if(user != null)
            {
                user.categories.Add(category);
                return true;
            }
            else
            {
                return false;
            }
        }
    }
}