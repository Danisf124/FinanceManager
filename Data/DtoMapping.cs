using System.Security.Cryptography.X509Certificates;
using System.Linq;
using FinanceManager.Data;
using FinanceManager.Models;

namespace FinanceManager.Data
{
    public static class DtoMapping
    {
        public static UserDto ToDto(this User u) => new(
            u.Name,
            u.Wallets.Select(w => w.ToDto()).ToList(),
            u.MountReports.Select(w => w.ToDto()).ToList()
        );
        
        public static WalletDto ToDto(this Wallet w) => new(
            w.Title,
            w.TotalMoney,
            w.Categories.Select(c => c.ToDto()).ToList(),
            w.WalletTransactions.Select(t => t.ToDto()).ToList()
        );

        public static CategoryDto ToDto(this Category c) => new(
            c.Title,
            c.CategoryLimit,
            c.SpentAmount,
            c.RemainingAmount,
            c.ExceededByAmount,
            c.UsagePercentage,
            c.CategoryLimitStatus.ToString(),
            c.CategoryTransactions.Select(t => t.ToDto()).ToList()
        );

        public static TransactionDto ToDto(this Transaction t) => new(
            t.WalletId,
            t.CategoryId,
            t.Amount,
            t.TransactionDate
        );

        public static MonthlyReportDto ToDto(this MonthlyReport mr) => new(
            mr.MonthlySpending,
            mr.MonthlyCategoriesStatus,
            mr.TopSpendingCategories,
            mr.TopExceededCategories,
            mr.MonthlySpendingDynamics
        );
    }
}