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

        public List<UserDto> GetUsers()
        {
            var usersDto = new List<UserDto>();
            foreach(var user in _users.GetAllUsers())
            {
                var userDto = new UserDto(user.Name, user.Wallets);
                usersDto.Add(userDto);
            }
            return usersDto;
        }

        public UserDto GetUser(int userId)
        {
            var user = _users.GetById(userId);
            if(user == null)
                return null;
            return new UserDto(user.Name, user.Wallets);
        }

        public bool AddUser(CreateUserDto newUser)
        {
            if(newUser == null)
                return false;
            _users.Add(new User{Id = newUser.Id, Name = newUser.Name});
            return true;
        }
    }
}