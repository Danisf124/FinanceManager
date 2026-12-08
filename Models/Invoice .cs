
namespace FinanceManager.Models
{
    public class Invoice 
    {
        public int Id {get; set;}
        public string Title{get; set;} = "";
        public int UserId {get; set;}
        public decimal TotalMoney {get; set;}
    }
}