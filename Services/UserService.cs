using FinanceManager.Data;
using FinanceManager.Models;

namespace FinanceManager.Services
{
    public class UserService : IUserService
    {
        private UserListHolder _userList = new UserListHolder();

        private int _nextId = 1;

        public List<User> GetUsers() => _userList.Users;

        public User GetUser(int userId)
        {
            var user = _userList.Users.FirstOrDefault(u => u.Id == userId);
            if(user == null)
                return null;
            return user;
        }

        public bool AddUser(User newUser)
        {
            if(newUser == null)
                return false;

            _userList.Users.Add(newUser);
            return true;
        }
    }
}