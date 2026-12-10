using FinanceManager.Models;
using FinanceManager.Data;

namespace FinanceManager.Services
{
    public class WalletService : IWalletService
    {
        private IWalletRepository _wallets;
        private IUserRepository _users;
        
        public WalletService(IUserRepository users, IWalletRepository walletRepository)
        {
            _users = users;
            _wallets = walletRepository;
        }

        public List<Wallet> GetAllWallets() => _wallets.GetAllWallets();

        public Wallet GetWallet(int walletId)
        {
            var invoice = _wallets.GetById(walletId);
            if(invoice == null)
                return null;
            return invoice;
        }

        public bool AddWallet(Wallet wallet)
        {
            if(wallet == null)
                return false;
            _wallets.Add(wallet);
            
            var user =  _users.GetById(wallet.UserId);
            if(user == null)
                return false;
            user.Wallets.Add(wallet);
            return true;
        }
        /*public bool DeleteInvoice(int invoiceId)
        {
            var invoice = _invoices.GetById(invoiceId);
            if(invoice == null)
                return false;
            //_invoices.Remove(invoice);
            return true;
        }*/
    }
}