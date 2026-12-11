using FinanceManager.Models;
using FinanceManager.Data;
using Microsoft.VisualBasic;

namespace FinanceManager.Services
{
    public class WalletService : IWalletService
    {
        private IWalletRepository _wallets;
        private IUserRepository _users;
        private ICategoryRepository _categories;
        
        public WalletService(IUserRepository users, IWalletRepository walletRepository, ICategoryRepository categories)
        {
            _users = users;
            _wallets = walletRepository;
            _categories = categories;
        }

        public List<WalletDto> GetAllWallets()
        {
            var walletsDto = new List<WalletDto>();
            foreach(var wallet in _wallets.GetAllWallets())
            {
                walletsDto.Add(new WalletDto(wallet.Title, wallet.TotalMoney, GetWalletCategories()));
            }
            return walletsDto;
        }

        public WalletDto GetWallet(int walletId)
        {
            var wallet = _wallets.GetById(walletId);
            if(wallet == null)
                return null;
            return new WalletDto(wallet.Title, wallet.TotalMoney, GetWalletCategories());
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

        private List<CategoryDto> GetWalletCategories()
        {
            var categories = new List<CategoryDto>();

            foreach(var category in _categories.GetAllCategories())
            {
               var categoryDto = new CategoryDto
               (
                    category.Title,
                    category.CategoryLimit,
                    category.SpentAmount,
                    category.RemainingAmount,
                    category.ExceededByAmount,
                    category.UsagePercentage,
                    category.CategoryLimitStatus.ToString()
               );
               categories.Add(categoryDto);
            }
            return categories;
        }



    }
}