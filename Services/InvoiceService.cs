using FinanceManager.Models;
using FinanceManager.Data;

namespace FinanceManager.Services
{
    public class InvoiceService : IInvoiceService
    {
        private List<Invoice> _invoices = new List<Invoice>();
        private IUserRepository _users;
        private int _nextId = 1;
        
        public InvoiceService(IUserRepository users)
        {
            _users = users;
        }

        public bool CreateInvoice(string title, int userId, decimal totalMoney = 0.0m)
        {
            if(string.IsNullOrWhiteSpace(title))
                return false;
            
            var newInvoice = new Invoice
            {
                Id = _nextId++,
                Title = title,
                UserId = userId,
                TotalMoney = totalMoney
            };
            _invoices.Add(newInvoice);

            var user = _users.GetById(userId);
            if(user == null)
                return false;
            
            user.Invoices.Add(newInvoice);

            return true;
        }
        public bool DeleteInvoice(int invoiceId)
        {
            var invoice = _invoices.FirstOrDefault(i => i.Id == invoiceId);
            if(invoice != null)
            {
                _invoices.Remove(invoice);
                return true;
            }
            else
                return false;
        }
    }
}