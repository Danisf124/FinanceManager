
namespace FinanceManager.Models
{
    public class MonthlyReport
    {
        public int Id {get; set;}
        public int UserId {get; set;}
        public decimal Spending {get; set;}
        public List<string> CategoriesStatus {get; set;} = new List<string>();
        public List<Category> TopSpendingCategories {get; set;} = new List<Category>(3);
        public List<Category> TopExceededCategories {get; set;} = new List<Category>(3);
        public decimal? SpendingDynamics {get; set;}

    }
}