using FinanceManager.Data;
using FinanceManager.Models;

namespace FinanceManager.Services
{
    public class UserService : IUserService
    {
        private IUserRepository _users;
        private IWalletRepository _wallets;

        public UserService(IUserRepository users, IWalletRepository wallets)
        {
            _users = users; 
            _wallets = wallets;
        }

        public List<UserDto> GetUsers()
        {

            var usersDto = new List<UserDto>();
            foreach(var user in _users.GetAllUsers())
            {
                usersDto.Add(new UserDto(user.Name, GetUserWallets()));
            }
            return usersDto;
        }

        public UserDto GetUser(int userId)
        {

            var user = _users.GetById(userId);
            if(user == null)
                return null;
            return new UserDto(user.Name, GetUserWallets());
        }

        public bool AddUser(CreateUserDto newUser)
        {
            if(newUser == null)
                return false;
            _users.Add(new User{Id = newUser.Id, Name = newUser.Name});
            return true;
        }

        private List<WalletDto> GetUserWallets()
        {
            var walletsDto = new List<WalletDto>();
            foreach(var wallet in _wallets.GetAllWallets())
            {
                walletsDto.Add(new WalletDto(wallet.Title, wallet.TotalMoney, wallet.Categories));
            }
            return walletsDto;
        }
    }
}