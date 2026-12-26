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
            decimal totalIncome = 0;

            int warningCount = 0;
            int exceededCount = 0;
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

                    if(category.CategoryLimitStatus == Models.Category.LimitStatus.Warning)
                        ++warningCount;

                    if(category.CategoryLimitStatus == Models.Category.LimitStatus.Exceeded)
                        ++exceededCount;
                }

                foreach(var transaction in wallet.Transactions)
                {
                    totalSpent += transaction.Amount;
                }

                totalIncome += wallet.TotalIncome;
            }
            decimal netCashFlow = totalIncome - totalSpent;

            return new MonthlyReportDto
            (
                user.Id,
                totalIncome,
                totalSpent,
                netCashFlow,
                warningCount,
                exceededCount, 
                monthlyCategoryReportDtos
            );
            
             
        }
    }
}