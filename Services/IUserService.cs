using FinanceManager.Models;
using FinanceManager.Data;

namespace FinanceManager.Services
{
    public interface IUserService
    {
        public List<UserDto> GetUsers();
        public UserDto GetUser(int userId);
        public bool AddUser(CreateUserDto newUser);
        //public bool CreateMonthlyReport(int userId);
    }
}