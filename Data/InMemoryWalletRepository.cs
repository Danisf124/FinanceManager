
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

        public List<Wallet> GetAllWallets() => _wallets;

        public void Add(Wallet wallet)
        {           
            _wallets.Add(wallet);
        }

    }
}