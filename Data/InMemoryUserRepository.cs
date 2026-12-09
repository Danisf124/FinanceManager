
using FinanceManager.Models;

namespace FinanceManager.Data
{
    public class InMemoryUserRepository : IUserRepository
    {
        private List<User> _users = new List<User>();

        public List<User> GetAllUsers() => _users;

        public User? GetById(int userId)
        {
            var user = _users.FirstOrDefault(u => u.Id == userId);
            if(user == null)
                return null;
            return user;
        }

        public bool Add(User user)
        {
            if(user == null)
                return false;
            _users.Add(user);
            return true;
        }
    }
}