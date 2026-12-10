using FinanceManager.Models;

namespace FinanceManager.Data
{
    public interface IWalletRepository
    {
        public Wallet? GetById(int walletId);
        public List<Wallet> GetAllWallets();
        public void Add(Wallet wallet);
    }
}