
using FinanceManager.Models;

namespace FinanceManager.Services
{
    public interface IInvoiceService
    {
        public List<Invoice> GetAllInvoices();
        public Invoice GetInvoice(int invoiceId);
        public bool AddInvoice(Invoice invoice);
       // public bool DeleteInvoice(int invoiceId);
        
    }
}