using FinanceManager.Data.RepositoryInterfaces;
using FinanceManager.Models;


namespace FinanceManager.Data
{
    public class InMemoryUserRepository : IUserRepository
    {
        private List<User> _users = new List<User>();

        public List<User> GetAll() => _users;

        public User? GetById(int userId)
        {
            var user = _users.FirstOrDefault(u => u.Id == userId);
            return user;
        }

        public void Add(User user)
        {
            _users.Add(user);
        }

        public List<Wallet> GetWallet(int userId)
        {
            var user = GetById(userId);
            return user.Wallets;
        }

        public void Delete(User user)
        {
            _users.Remove(user);
        }
    }
}