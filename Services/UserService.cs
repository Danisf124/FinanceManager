using FinanceManager.Data.DTO;
using FinanceManager.Models;
using FinanceManager.Data.RepositoryInterfaces;
using FinanceManager.Services.ServicesInterfaces;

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
            foreach (var user in _users.GetAll())
            {
                usersDto.Add(new UserDto(user.Name,GetUserWallets(user.Id), GetUserReports(user.Id)));
            }
            return usersDto;
        }

        public UserDto GetUser(int userId)
        {

            var user = _users.GetById(userId);
            if(user == null)
                return null;
            return new UserDto(user.Name, GetUserWallets(userId), GetUserReports(user.Id));
        }

        public bool AddUser(CreateUserDto newUser)
        {
            if(newUser == null)
                return false;
            _users.Add(new User{Id = newUser.Id, Name = newUser.Name});

            return true;
        }


        private List<WalletDto> GetUserWallets(int userId)
        {
            var user = _users.GetById(userId);
            if(user == null)
                return null;
            
            var wallets = 
            user.Wallets
            .Select(w => w.ToDto())
            .ToList();
            return wallets;
        }
        private List<MonthlyReportDto> GetUserReports(int userId)
        {
            var user = _users.GetById(userId);
            if(user == null)
                return null;

            var userReports =
            user.MountReports
            .Select(mr => mr.ToDto())
            .ToList();
            return userReports;
        }
        
        
    }
}