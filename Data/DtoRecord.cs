using System.Transactions;
using FinanceManager.Data;
using FinanceManager.Models;

namespace FinanceManager.Data
{   

    // User DTO
    public record UserDto(string Name, List<WalletDto> Wallets, List<MonthlyReportDto> MonthlyReports);
    public record CreateUserDto(string Name, int Id);
    
    // Wallet DTo
    public record WalletDto(string Title, decimal TotalMoney, List<CategoryDto> Categories, List<TransactionDto> WalletTransactions);
    public record CreateWalletDto(string Title, int UserId, decimal TotalMoney, int Id );

    // Category DTO
    public record CategoryDto(
        string Title,
        decimal? CategoryLimit,
        decimal SpentAmount,
        decimal? RemainingAmount,
        decimal? ExceededByAmount,
        decimal? UsagePercentage,
        string CategoryLimitStatus,
        List<TransactionDto> CategoryTransactions
        );
    public record CreateCategoryDto(string Title, int WalletId, int Id, decimal? CategoryLimit);

    // Transaction DTO
    public record TransactionDto(int WalletId, int CategoryId, decimal Amount, DateTime TransactionDate);
    public record CreateTransactionDto(int WalletId, int CategoryId, int Id, decimal Amount);

    // Monthly report DTO
    public record MonthlyReportDto(decimal MonthlySpending, List<string> MonthlyCategoriesStatus, List<Category> TopSpendingCategories, List<Category> TopExceededCategories, decimal? MonthlySpendingDynamics);
}
