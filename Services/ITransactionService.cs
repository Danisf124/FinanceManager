using FinanceManager.Models;
using FinanceManager.Data;


namespace FinanceManager.Services
{
    public interface ITransactionService
    {
        public TransactionDto GetTransaction(int transactionId);
        public List<TransactionDto> GetAllTransactions();
        public bool AddTransaction(CreateTransactionDto newTransaction);
    }
}