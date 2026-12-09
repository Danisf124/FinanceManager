using FinanceManager.Data;
using FinanceManager.Models;

namespace FinanceManager.Services
{
    public class UserService : IUserService
    {
        private UserListHolder _userList = new UserListHolder();

        private int _nextId = 1;

        public bool CreateUser(string name)
        {
            if(string.IsNullOrWhiteSpace(name))
                return false;

            name.Trim();

            var user = new User
            {
                Id = _nextId++,
                Name = name
            };
            _userList.Users.Add(user);
            
            return true;
        }
    }
}