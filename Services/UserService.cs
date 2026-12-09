using FinanceManager.Data;
using FinanceManager.Models;

namespace FinanceManager.Services
{
    public class UserService : IUserService
    {
        private IUserRepository _users;

        public UserService(IUserRepository users)
        {
            _users = users; 
        }

        public List<User> GetUsers() => _users.GetAllUsers();

        public User GetUser(int userId)
        {
            var user = _users.GetById(userId);
            if(user == null)
                return null;
            return user;
        }

        public bool AddUser(User newUser)
        {
            if(newUser == null)
                return false;

            _users.Add(newUser);
            return true;
        }
    }
}