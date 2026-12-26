using FinanceManager.Services.ServicesInterfaces;
using FinanceManager.Data.DTO;
using Microsoft.AspNetCore.Mvc;

namespace FinanceManager.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CategoryController : ControllerBase
    {
        private readonly ICategoryService _categoryService;
        private readonly ITransactionService _transactionService;
        public CategoryController(ICategoryService categoryService, ITransactionService transactionService)
        {
            _categoryService = categoryService;
            _transactionService = transactionService;
        }

        // api/category
        [HttpGet]
        public ActionResult<List<CategoryDto>> GetCategories()
        {
            var categories = _categoryService.GetCategories();
            if(categories.Count == 0)
            {
                return Ok(categories);
            }
            return categories;
        }

        // api/category/{id}
        [HttpGet("{id}")]
        public ActionResult<CategoryDto> GetCategory(int categoryId)
        {
            var category = _categoryService.GetCategory(categoryId);
            if(category == null)
                return NotFound();
            return category;
        }

        // api/category
        [HttpPost]
        public IActionResult AddCategory(CreateCategoryDto category)
        {
            var created = _categoryService.AddCategory(category);
            return CreatedAtAction(nameof(GetCategory), new { id = created }, created);  
        }

        [HttpDelete("{id:int}")]
        public IActionResult Delete(int id)
        {
            var deleted = _categoryService.Delete(id);
            if(deleted == false)
                return NotFound();
            return Ok();
        }

        [HttpPatch("title/{id:int}")]
        public IActionResult UpdateTitle(int id, string title)
        {
            var updated = _categoryService.UpdateTitle(id, title);
            if(updated == false)
                return NotFound();
            return Ok();
        }

        [HttpPatch("title/{id:int}")]
        public IActionResult UpdateLimit(int id, decimal? limit)
        {
            var updated = _categoryService.UpdateLimit(id, limit);
            if(updated == false)
                return NotFound();
            return Ok();
        }


        // api/category/transaction
        [HttpPost("transaction")] 
        public IActionResult AddTransaction(CreateTransactionDto newTransaction)
        {
            var created = _transactionService.AddTransaction(newTransaction);
            return CreatedAtAction(nameof(GetCategoryTransaction), new { id = created }, created);  
        }

        // api/category/transaction
        [HttpGet("transaction")]
        public ActionResult<List<TransactionDto>> GetCategoryTransactions()
        {
            var transactions = _transactionService.GetAllTransactions();
            if(transactions.Count == 0)
                return Ok(transactions);
            return transactions;
        }

        // api/category/transaction/{id}
        [HttpGet("transaction/{id}")]
        public ActionResult<TransactionDto> GetCategoryTransaction(int id)
        {
            var transaction = _transactionService.GetTransaction(id);
            if(transaction == null)
                return NotFound();
            return transaction;
        }

    }
}