
namespace FinanceManager.Services
{
    public interface IInvoiceService
    {
        public bool CreateInvoice(string title, int userId, decimal totalMoney);
        public bool DeleteInvoice(int invoiceId);
        
    }
}