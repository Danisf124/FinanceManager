using FinanceManager.Services.ServicesInterfaces;
using FinanceManager.Data.DTO;
using Microsoft.AspNetCore.Mvc;

namespace FinanceManager.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class WalletController : ControllerBase
    {
        private readonly IWalletService _walletService;
        private readonly ITransactionService _transactionService;
        public record AmountRequest(decimal Amount);

        public WalletController(IWalletService walletService, ITransactionService transactionService)
        {
            _walletService = walletService;
            _transactionService = transactionService;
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
        public IActionResult AddWallet(CreateWalletDto wallet)
        {
            var created = _walletService.AddWallet(wallet);
            return CreatedAtAction(nameof(GetWallet), new { id = created }, created);  
        }

        [HttpPatch("title/{id:int}")]
        public IActionResult UpdateTitle(int id, string title)
        {
            var updated = _walletService.UpdateTitle(id, title);
            if(updated == false)
                return NotFound();
            return Ok();
        }

        [HttpDelete("{id:int}")]
        public IActionResult Delete(int id)
        {
            var deleted = _walletService.Delete(id);
            if(deleted == false)
                return NotFound();
            return Ok();
        }

        // api/wallet/{id}/deposit/
        [HttpPost("{id:int}/deposit")]
        public IActionResult DepositWallet(int id, [FromBody] AmountRequest request)
        {
            if (request.Amount <= 0)
                return BadRequest("Сума має бути більшою за нуль");

            var success = _walletService.DepositWallet(id, request.Amount);
            if (!success)
                return NotFound();

            return Ok();
        }

        // api/wallet/transaction
        [HttpGet("transaction")]
        public ActionResult<List<TransactionDto>> GetWalletTransactions()
        {
            var transactions = _transactionService.GetAllTransactions();
            if(transactions.Count == 0)
                return Ok(transactions);
            return transactions;
        }

        // api/wallet/transaction/{id}
        [HttpGet("transaction/{id}")]
        public ActionResult<TransactionDto> GetWalletTransaction(int id)
        {
            var transaction = _transactionService.GetTransaction(id);
            if(transaction == null)
                return NotFound();
            return transaction;
        }

    }
}