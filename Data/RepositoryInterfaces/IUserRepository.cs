using FinanceManager.Models;

namespace FinanceManager.Data.RepositoryInterfaces
{
    public interface IUserRepository
    {
        public User? GetById(int userId);
        public List<User> GetAll();
        public void Add(User user);
        public List<Wallet> GetWallet(int userId);
        public void Delete(User user);
    }
}