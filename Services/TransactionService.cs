using FinanceManager.Models;
using FinanceManager.Data.DTO;
using FinanceManager.Data.RepositoryInterfaces;
using FinanceManager.Services.ServicesInterfaces;

namespace FinanceManager.Services
{
    public class TransactionService : ITransactionService
    {
        private ITransactionRepository _transaction;
        private IWalletRepository _wallets;
        private ICategoryRepository _categories;

        public TransactionService(ITransactionRepository transactions, IWalletRepository wallets, ICategoryRepository categories)
        {
            _transaction = transactions;
            _wallets = wallets;
            _categories = categories;
        }

        public TransactionDto? GetTransaction(int transactionId)
        {
            var transaction = _transaction.GetById(transactionId);
            if(transaction == null)
                return null;
            return new TransactionDto(transaction.WalletId, transaction.CategoryId, transaction.Amount, transaction.TransactionDate);
        }

        public List<TransactionDto> GetAllTransactions()
        {
            var transactionDto = new List<TransactionDto>();
            foreach(var transaction in _transaction.GetAll())
            {
                transactionDto.Add(new TransactionDto(transaction.WalletId, transaction.CategoryId, transaction.Amount, transaction.TransactionDate));
            }
            return transactionDto;
        }

        public bool AddTransaction(CreateTransactionDto newTransaction)
        {
            if(newTransaction == null)
                return false;

            if(newTransaction.Amount <0)
            {    
                Console.WriteLine("DEBUG: Transaction amount can't be leas than zero");
                return false;
            }
            
            var transaction = new Transaction
            {
                Id = newTransaction.Id,
                WalletId = newTransaction.WalletId,
                CategoryId = newTransaction.CategoryId,
                Amount = newTransaction.Amount,
                TransactionDate = DateTime.Now
            };

            var wallet = _transaction.GetWallet(transaction.Id, _wallets.GetAll());
            if(wallet == null)
            {
                Console.WriteLine("DEBUG: Can't find wallet by id");
                return false;
            }
            var category = _transaction.GetCategory(transaction.Id, _categories.GetAll());
            if(category == null)
            {
                Console.WriteLine("DEBUG: Can't find category by id");
                return false;
            }

            if(transaction.Amount > wallet.TotalMoney)
            {
                Console.WriteLine("DEBUG: Wallet don't have enough money to compleat this transaction");   
                return false;
            }

            _transaction.Add(transaction);

            wallet.TotalMoney -= transaction.Amount;
            wallet.Transactions.Add(transaction);

            category.SpentAmount += transaction.Amount;

            if(category.Limit.HasValue)
            {
                category.RemainingAmount = category.Limit - category.SpentAmount;

                if(category.SpentAmount > category.Limit)
                    category.ExceededByAmount = (category.Limit - category.SpentAmount)*-1;

                category.UsagePercentage = category.SpentAmount / category.Limit * 100;
                
                decimal usagePercentage = category.UsagePercentage.Value;
                Math.Round(usagePercentage, 1);
                category.UsagePercentage = usagePercentage;   

                if(category.UsagePercentage >= 80 && category.UsagePercentage < 100)
                {
                    category.CategoryLimitStatus = Category.LimitStatus.Warning;
                }
                else if(category.UsagePercentage > 100)
                {
                    category.CategoryLimitStatus = Category.LimitStatus.Exceeded;
                    category.RemainingAmount = 0;
                }
            }

            category.Transactions.Add(transaction);

            return true;
        }

    }
}