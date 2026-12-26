using FinanceManager.Data.DTO;
using FinanceManager.Data.RepositoryInterfaces;
namespace FinanceManager.Services.ServicesInterfaces
{
    public class MonthlyReportService : IMonthlyReportService
    {
        private IUserRepository _users;

        public MonthlyReportService(IUserRepository users)
        {
            _users = users;
        }

        public MonthlyReportDto? CreateMonthlyReport(int userId)
        {
            var user = _users.GetById(userId);
            if(user == null)
                return null;

            var wallets = _users.GetWallet(user.Id);
            if(wallets == null)
                return null;

            var monthlyCategoryReportDtos  = new List<MonthlyCategoryReportDto>();
            decimal totalSpent = 0;

            foreach(var wallet in wallets)
            {
                foreach(var category in wallet.Categories)
                {
                    var monthlyCategoryReport = new MonthlyCategoryReportDto
                    (
                        CategoryId: category.Id,
                        Title: category.Title,
                        Limit: category.Limit,
                        SpentAmount: category.SpentAmount,
                        RemainingAmount: category.RemainingAmount,
                        ExceededByAmount: category.ExceededByAmount,
                        UsagePercentage: category.UsagePercentage,
                        Status: category.CategoryLimitStatus.ToString()
                    );

                    monthlyCategoryReportDtos.Add(monthlyCategoryReport);
                }

                foreach(var transaction in wallet.Transactions)
                {
                    totalSpent += transaction.Amount;
                }
                
            }

            return new MonthlyReportDto(user.Id, totalSpent, monthlyCategoryReportDtos);
            
             
        }
    }
}