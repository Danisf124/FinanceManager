using FinanceManager.Models;
using FinanceManager.Data;
using System.Linq.Expressions;
using Microsoft.AspNetCore.Mvc.TagHelpers;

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
            foreach(var transaction in _transaction.GetAllTransactions())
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

            var wallet = _wallets.GetById(transaction.WalletId);
            if(wallet == null)
            {
                Console.WriteLine("DEBUG: Can't find wallet by id");
                return false;
            }
            var category = _categories.GetById(transaction.CategoryId);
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
            wallet.WalletTransactions.Add(transaction);

            category.SpentAmount += transaction.Amount;

            if(category.CategoryLimit.HasValue)
            {
                category.RemainingAmount = category.CategoryLimit - category.SpentAmount;

                if(category.SpentAmount > category.CategoryLimit)
                    category.ExceededByAmount = (category.CategoryLimit - category.SpentAmount)*-1;

                category.UsagePercentage = category.SpentAmount / category.CategoryLimit * 100;
                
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

            category.CategoryTransactions.Add(transaction);

            return true;
        }

    }
}