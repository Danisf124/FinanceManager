using FinanceManager.Data.RepositoryInterfaces;
using FinanceManager.Models;

namespace FinanceManager.Data
{
    public class InMemoryWalletRepository : IWalletRepository
    {
        private List<Wallet> _wallets = new List<Wallet>();
    
        public Wallet? GetById(int walletId)
        {
            var wallet = _wallets.FirstOrDefault(w => w.Id == walletId);
            return wallet;
        }

        public List<Wallet> GetAll() => _wallets;

        public void Add(Wallet wallet)
        {           
            _wallets.Add(wallet);
        }

        public User? GetUser(int walletId, List<User> users)
        {
            var wallet = GetById(walletId);
            var user = users.FirstOrDefault(u => u.Id == wallet.UserId);
            return user;
        }

        public void Delete(Wallet wallet)
        {
            _wallets.Remove(wallet);
        }

        



    }
}