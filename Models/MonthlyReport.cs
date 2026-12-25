
namespace FinanceManager.Models
{
    public class MonthlyReport
    {
        public int Id {get; set;}
        public int UserId {get; set;}
        public decimal Spending {get; set;}
        public List<string> CategoriesStatus {get; set;} = new List<string>();
        public decimal? SpendingDynamics {get; set;}

    }
}