using FinanceManager.Models;
using FinanceManager.Data;

namespace FinanceManager.Services
{
    public class InvoiceService : IInvoiceService
    {
        private IInvoiceRepository _invoices;
        private IUserRepository _users;
        
        public InvoiceService(IUserRepository users, IInvoiceRepository invoiceRepository)
        {
            _users = users;
            _invoices = invoiceRepository;
        }

        public List<Invoice> GetAllInvoices() => _invoices.GetAllInvoices();

        public Invoice GetInvoice(int invoiceId)
        {
            var invoice = _invoices.GetById(invoiceId);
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