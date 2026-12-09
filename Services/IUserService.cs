using FinanceManager.Models;

namespace FinanceManager.Services
{
    public interface IUserService
    {
        public List<User> GetUsers();
        public User GetUser(int userId);
        public bool AddUser(User newUser);
    }
}