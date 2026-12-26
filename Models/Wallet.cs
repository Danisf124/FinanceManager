
namespace FinanceManager.Models
{
    public class Wallet 
    {
        public int Id {get; set;}
        public string Title{get; set;} = "";
        public int UserId {get; set;}
        public decimal TotalMoney {get; set;}
        public decimal TotalIncome {get; set;}
        public List<Category> Categories {get; set;} = new List<Category>();
        public List<Transaction> Transactions {get; set;} = new List<Transaction>();
    }
}