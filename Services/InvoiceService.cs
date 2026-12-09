using FinanceManager.Models;

namespace FinanceManager.Services
{
    public class InvoiceService : IInvoiceService
    {
        private List<Invoice> _invoices = new List<Invoice>();
        private int _nextId = 1;

        public bool CreateInvoice(string title, int userId, decimal totalMoney = 0.0m)
        {
            if(title != null)
            {
                var newInvoice = new Invoice
                {
                    Id = _nextId++,
                    Title = title,
                    UserId = userId,
                    TotalMoney = totalMoney
                };
                _invoices.Add(newInvoice);
                return true;
            }
            else
                return false;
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