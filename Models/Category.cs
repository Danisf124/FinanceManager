
namespace FinanceManager.Models
{
    public class Category
    {
        public int Id {get; set;}
        public string Title {get; set;} = "";
        public decimal? CategoryLimit {get; set;} // Category can be without limit.
        public decimal CategoryMoneySpent {get; set;}
        
    }
}