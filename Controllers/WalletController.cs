using FinanceManager.Data;
using FinanceManager.Models;
using FinanceManager.Services;
using Microsoft.AspNetCore.Mvc;

namespace FinanceManager.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class WalletController : ControllerBase
    {
        private readonly IWalletService _walletService;

        public WalletController(IWalletService walletService)
        {
            _walletService = walletService;
        }

        // api/wallet
        [HttpGet]
        public ActionResult<List<WalletDto>> GetAllWallets()
        {
            var wallets = _walletService.GetAllWallets();
            if(wallets.Count == 0)
            {
                Ok(wallets);
            }
            return wallets;
        }

        // api/wallet/{id}
        [HttpGet("{id}")]
        public ActionResult<WalletDto> GetWallet(int walletId)
        {
            var wallet = _walletService.GetWallet(walletId);
            if(wallet == null)
                return NotFound();
            return wallet;
        }

        // api/wallet
        [HttpPost]
        public IActionResult AddInvoice(CreateWalletDto wallet)
        {
            var created = _walletService.AddWallet(wallet);
            return CreatedAtAction(nameof(GetWallet), new { id = created }, created);  
        }
    }
}