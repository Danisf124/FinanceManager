
using FinanceManager.Models;

namespace FinanceManager.Data
{
    public class InMemoryInvoiceRepository : IInvoiceRepository
    {
        private List<Invoice> _invoices = new List<Invoice>();
    
        public Invoice? GetById(int invoiceId)
        {
            var invoice = _invoices.FirstOrDefault(i => i.Id == invoiceId);
            if(invoice == null)
                return null;
            return invoice;
        }
        public List<Invoice> GetAllInvoices() => _invoices;
        public bool Add(Invoice invoice)
        {
            if(invoice == null)
                return false;
            _invoices.Add(invoice);
            return true;
        }
    }
}