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

        public TransactionDto GetTransaction(int transactionId)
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
            var transaction = new Transaction
            {
                Id = newTransaction.Id,
                WalletId = newTransaction.WalletId,
                CategoryId = newTransaction.CategoryId,
                Amount = newTransaction.Amount,
                TransactionDate = DateTime.Now
            };

            _transaction.Add(transaction);

            var wallet = _wallets.GetById(transaction.WalletId);
            if(wallet == null)
                return false;
            wallet.WalletTransactions.Add(transaction);

            var category = _categories.GetById(transaction.CategoryId);
            if(category == null)
                return false;
            category.CategoryTransactions.Add(transaction);

            return true;
        }

    }
}