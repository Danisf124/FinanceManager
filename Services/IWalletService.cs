
using FinanceManager.Models;

namespace FinanceManager.Services
{
    public interface IWalletService
    {
        public List<Wallet> GetAllWallets();
        public Wallet GetWallet(int walletId);
        public bool AddWallet(Wallet wallet);
       // public bool DeleteWallet(int invoiceId);
        
    }
}