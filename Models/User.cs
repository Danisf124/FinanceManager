
namespace FinanceManager.Models
{
    public class User
    {
        public int Id {get; set;}
        public string Name {get; set;} = "";
        public List<Category> Categories {get; set;} = new List<Category>();
        public List<Invoice> Invoices {get; set;} = new List<Invoice>();
    }
}