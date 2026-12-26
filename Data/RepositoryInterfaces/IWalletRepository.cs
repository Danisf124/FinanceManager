using FinanceManager.Models;

namespace FinanceManager.Data.RepositoryInterfaces
{
    public interface IWalletRepository
    {
        public Wallet? GetById(int walletId);
        public List<Wallet> GetAll();
        public void Add(Wallet wallet);
        public User? GetUser(int walletId, List<User> users); 
        public void Delete(Wallet wallet);
    }
}