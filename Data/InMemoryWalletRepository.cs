
using FinanceManager.Models;

namespace FinanceManager.Data
{
    public class InMemoryWalletRepository : IWalletRepository
    {
        private List<Wallet> _wallets = new List<Wallet>();
    
        public Wallet? GetById(int walletId)
        {
            var wallet = _wallets.FirstOrDefault(w => w.Id == walletId);
            if(wallet == null)
                return null;
            return wallet;
        }
        public List<Wallet> GetAllWallets() => _wallets;
        public bool Add(Wallet wallet)
        {
            if(wallet == null)
                return false;
            _wallets.Add(wallet);
            return true;
        }
    }
}