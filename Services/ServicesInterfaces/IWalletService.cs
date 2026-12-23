using FinanceManager.Data.DTO;
using FinanceManager.Models;

namespace FinanceManager.Services.ServicesInterfaces
{
    public interface IWalletService
    {
        public List<WalletDto> GetAllWallets();
        public WalletDto GetWallet(int walletId);
        public bool AddWallet(CreateWalletDto newWallet);
        public bool DepositWallet(int walletId, decimal amount);
       // public bool DeleteWallet(int invoiceId);
        
    }
}