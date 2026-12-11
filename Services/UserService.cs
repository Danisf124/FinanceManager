using FinanceManager.Data;
using FinanceManager.Models;
using Microsoft.AspNetCore.Components.Web;

namespace FinanceManager.Services
{
    public class UserService : IUserService
    {
        private IUserRepository _users;
        private IWalletRepository _wallets;
        private ICategoryRepository _categories;

        public UserService(IUserRepository users, IWalletRepository wallets, ICategoryRepository categories)
        {
            _users = users; 
            _wallets = wallets;
            _categories = categories;
        }

        public List<UserDto> GetUsers()
        {

            var usersDto = new List<UserDto>();
            foreach(var user in _users.GetAllUsers())
            {
                usersDto.Add(new UserDto(user.Name, GetAllUserWallets()));
            }
            return usersDto;
        }

        public UserDto GetUser(int userId)
        {

            var user = _users.GetById(userId);
            if(user == null)
                return null;
            return new UserDto(user.Name, GetUserWallets(userId));
        }

        public bool AddUser(CreateUserDto newUser)
        {
            if(newUser == null)
                return false;
            _users.Add(new User{Id = newUser.Id, Name = newUser.Name});
            return true;
        }

        private List<WalletDto> GetUserWallets(int userId) =>
        _wallets.GetAllWallets()
        .Where(w => w.UserId == userId)
        .Select(w => w.ToDto())
        .ToList();

        private List<WalletDto> GetAllUserWallets() =>
        _wallets.GetAllWallets()
        .Select(w => w.ToDto())
        .ToList();

        
    }
}