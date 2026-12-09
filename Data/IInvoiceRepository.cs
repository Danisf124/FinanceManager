using FinanceManager.Models;

namespace FinanceManager.Data
{
    public interface IInvoiceRepository
    {
        public Invoice? GetById(int invoiceId);
        public List<Invoice> GetAllInvoices();
        public bool Add(Invoice invoice);
    }
}