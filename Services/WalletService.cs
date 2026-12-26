using FinanceManager.Models;
using FinanceManager.Data.DTO;
using FinanceManager.Data.RepositoryInterfaces;
using FinanceManager.Services.ServicesInterfaces;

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

        public List<WalletDto> GetAllWallets()
        {
            var walletsDto = new List<WalletDto>();
            foreach(var wallet in _wallets.GetAll())
            {
                walletsDto.Add(new WalletDto(wallet.Title, wallet.TotalMoney, wallet.TotalIncome,GetCategories(wallet.Id), GetTransactions(wallet.Id)));
            }
            return walletsDto;
        }

        public WalletDto? GetWallet(int walletId)
        {
            var wallet = _wallets.GetById(walletId);
            if(wallet == null)
                return null;
            return new WalletDto(wallet.Title, wallet.TotalMoney, wallet.TotalIncome, GetCategories(walletId), GetTransactions(walletId));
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

        public bool Delete(int invoiceId)
        {
            var wallet = _wallets.GetById(invoiceId);
            if(wallet == null)
                return false;
            _wallets.Delete(wallet);
            return true;
        }

        public bool UpdateTitle(int walletId, string title)
        {
            var wallet = _wallets.GetById(walletId);
            if(wallet == null)
                return false;
            wallet.Title = title;
            return true;
        }

        public bool DepositWallet(int walletId, decimal amount)
        {
            var wallet = _wallets.GetById(walletId);
            if(wallet == null)
                return false;
            wallet.TotalMoney += amount;
            wallet.TotalIncome += amount;
            return true;
        }

        private List<CategoryDto> GetCategories(int walletId)
        {
            var wallet = _wallets.GetById(walletId);
            if(wallet == null)
                return null;

            var categories = 
            wallet.Categories
            .Select(c => c.ToDto())
            .ToList();
            return categories;
        }

        
        private List<TransactionDto> GetTransactions(int walletId)
        {
            var wallet = _wallets.GetById(walletId);
            if(wallet == null)
                return null;

            var transactions = 
            wallet.Transactions
            .Select(t => t.ToDto())
            .ToList();
            return transactions;
        }



    }
}