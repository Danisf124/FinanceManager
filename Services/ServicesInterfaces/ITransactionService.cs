using FinanceManager.Data.DTO;

namespace FinanceManager.Services.ServicesInterfaces
{
    public interface ITransactionService
    {
        public TransactionDto GetTransaction(int transactionId);
        public List<TransactionDto> GetAllTransactions();
        public bool AddTransaction(CreateTransactionDto newTransaction);
    }
}