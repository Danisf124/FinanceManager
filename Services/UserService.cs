using FinanceManager.Data;
using FinanceManager.Models;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Mvc.TagHelpers;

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
            foreach (var user in _users.GetAllUsers())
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


        private List<WalletDto> GetUserWallets(int userId) =>
        _wallets.GetAllWallets()
        .Where(w => w.UserId == userId)
        .Select(w => w.ToDto())
        .ToList();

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