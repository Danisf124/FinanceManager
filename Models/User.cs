
namespace FinanceManager.Models
{
    public class User
    {
        public int Id {get; set;}
        public string Name {get; set;} = "";
        public List<Wallet> Wallets {get; set;} = new List<Wallet>();
        public List<MonthlyReport> MountReports = new List<MonthlyReport>();
    }
}