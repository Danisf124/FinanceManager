using FinanceManager.Models;
using FinanceManager.Data;

namespace FinanceManager.Services
{
    public class InvoiceService : IInvoiceService
    {
        private List<Invoice> _invoices = new List<Invoice>();
        private IUserRepository _users;
        
        public InvoiceService(IUserRepository users)
        {
            _users = users;
        }

        public List<Invoice> GetAllInvoices() => _invoices;

        public Invoice GetInvoice(int invoiceId)
        {
            var invoice = _invoices.FirstOrDefault(i => i.Id == invoiceId);
            if(invoice == null)
                return null;
            return invoice;
        }

        public bool AddInvoice(Invoice invoice)
        {
            if(invoice == null)
                return false;
            _invoices.Add(invoice);
            
            var user =  _users.GetById(invoice.UserId);
            if(user == null)
                return false;
            user.Invoices.Add(invoice);
            return true;
        }
        public bool DeleteInvoice(int invoiceId)
        {
            var invoice = _invoices.FirstOrDefault(i => i.Id == invoiceId);
            if(invoice == null)
                return false;
            _invoices.Remove(invoice);
            return true;
        }
    }
}