
namespace FinanceManager.Models
{
    public class Category
    {
        public int Id {get; set;}
        public int WalletId {get; set;}
        public string Title {get; set;} = "";
        public decimal? CategoryLimit {get; set;} // Category can be without limit.
        public decimal SpentAmount {get; set;}
        public decimal? RemainingAmount {get; set;}
        public decimal? ExceededByAmount {get; set;}
        public decimal? UsagePercentage {get; set;}
        public enum LimitStatus
        {
            NoLimit,
            WithinLimit,
            Warning,
            Exceeded
        }
        public LimitStatus CategoryLimitStatus {get; set;}
        public List<Transaction> CategoryTransactions {get; set;} = new List<Transaction>();
    }
}