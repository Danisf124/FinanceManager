using FinanceManager.Models;

namespace FinanceManager.Data
{
    public interface IUserRepository
    {
        public User? GetById(int userId);
        public List<User> GetAllUsers();
        public bool Add(User user);
    }
}