using FinanceManager.Models;
using FinanceManager.Data;
using Microsoft.VisualBasic;
using Microsoft.AspNetCore.SignalR;

namespace FinanceManager.Services
{
    public class WalletService : IWalletService
    {
        private IWalletRepository _wallets;
        private IUserRepository _users;
        private ICategoryRepository _categories;
        private ITransactionRepository _transactions;
        
        public WalletService(IUserRepository users, IWalletRepository walletRepository, ICategoryRepository categories, ITransactionRepository transactions)
        {
            _users = users;
            _wallets = walletRepository;
            _categories = categories;
            _transactions = transactions;
        }

        public List<WalletDto> GetAllWallets()
        {
            var walletsDto = new List<WalletDto>();
            foreach(var wallet in _wallets.GetAllWallets())
            {
                walletsDto.Add(new WalletDto(wallet.Title, wallet.TotalMoney, GetAllWalletCategories(), GetAllWalletTransactions()));
            }
            return walletsDto;
        }

        public WalletDto GetWallet(int walletId)
        {
            var wallet = _wallets.GetById(walletId);
            if(wallet == null)
                return null;
            return new WalletDto(wallet.Title, wallet.TotalMoney, GetWalletCategories(walletId), GetWalletTransactions(walletId));
        }

        public bool AddWallet(CreateWalletDto newWallet)
        {
            if(newWallet == null)
                return false;
            var wallet = new Wallet{Id = newWallet.Id, Title = newWallet.Title, TotalMoney = newWallet.TotalMoney, UserId = newWallet.UserId};
            _wallets.Add(wallet);

            var user = _users.GetById(wallet.UserId);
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

        public bool DepositWallet(int walletId, decimal amount)
        {
            var wallet = _wallets.GetById(walletId);
            if(wallet == null)
                return false;
            wallet.TotalMoney += amount;
            return true;
        }

        private List<CategoryDto> GetWalletCategories(int walletId) =>
        _categories.GetAllCategories()
        .Where(c => c.WalletId == walletId)
        .Select(c => c.ToDto())
        .ToList();
        
        private List<CategoryDto> GetAllWalletCategories() =>
        _categories.GetAllCategories()
        .Select(c => c.ToDto())
        .ToList();

        private List<TransactionDto> GetWalletTransactions(int walletId) =>
        _transactions.GetAllTransactions()
        .Where(t => t.WalletId == walletId)
        .Select(t => t.ToDto())
        .ToList();

        private List<TransactionDto> GetAllWalletTransactions() =>
        _transactions.GetAllTransactions()
        .Select(t => t.ToDto())
        .ToList();
    }
}