using FinanceManager.Models;
using FinanceManager.Data;

namespace FinanceManager.Services
{
    public class InvoiceService : IInvoiceService
    {
        private List<Invoice> _invoices = new List<Invoice>();
        private UserListHolder _userList = new UserListHolder(); 
        private int _nextId = 1;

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

            var user = _userList.Users.FirstOrDefault(u => u.Id == userId);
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