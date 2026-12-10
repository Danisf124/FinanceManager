
using FinanceManager.Models;
using FinanceManager.Services;
using Microsoft.AspNetCore.Mvc;

namespace FinanceManager.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class InvoiceController : ControllerBase
    {
        private readonly IInvoiceService _invoiceService;

        public InvoiceController(IInvoiceService invoiceService)
        {
            _invoiceService = invoiceService;
        }

        // api/invoice
        [HttpGet]
        public ActionResult<List<Invoice>> GetAllInvoices()
        {
            var invoices = _invoiceService.GetAllInvoices();
            if(invoices.Count == 0)
            {
                Ok(invoices);
            }
            return invoices;
        }

        // api/invoice/{id}
        [HttpGet("{id}")]
        public ActionResult<Invoice> GetInvoice(int invoiceId)
        {
            var invoice = _invoiceService.GetInvoice(invoiceId);
            if(invoice == null)
                return NotFound();
            return invoice;
        }

        // api/invoice
        [HttpPost]
        public IActionResult AddInvoice(Invoice invoice)
        {
            var created = _invoiceService.AddInvoice(invoice);
            return CreatedAtAction(nameof(GetInvoice), new { id = created }, created);  
        }
    }
}