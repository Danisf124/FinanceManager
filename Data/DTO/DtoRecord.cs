using FinanceManager.Models;

namespace FinanceManager.Data.DTO
{   

    // User DTO
    public record UserDto
    (
        string Name, 
        List<WalletDto> Wallets, 
        List<MonthlyReportDto> MonthlyReports
    );

    public record CreateUserDto
    (
        string Name, 
        int Id
    );
    
    // Wallet DTO
    public record WalletDto
    (
        string Title, 
        decimal TotalMoney, 
        List<CategoryDto> Categories, 
        List<TransactionDto> Transactions
    );

    public record CreateWalletDto
    (
        string Title, 
        int UserId, 
        decimal TotalMoney, 
        int Id 
    );

    // Category DTO
    public record CategoryDto
    (
        string Title,
        decimal? CategoryLimit,
        decimal SpentAmount,
        decimal? RemainingAmount,
        decimal? ExceededByAmount,
        decimal? UsagePercentage,
        string LimitStatus,
        List<TransactionDto> Transactions
    );

    public record CreateCategoryDto
    (
        string Title, 
        int WalletId, 
        int Id, 
        decimal? Limit
    );

    // Transaction DTO
    public record TransactionDto
    (
        int WalletId, 
        int CategoryId, 
        decimal Amount, 
        DateTime TransactionDate
    );

    public record CreateTransactionDto
    (
        int WalletId, 
        int CategoryId, 
        int Id, 
        decimal Amount
    );

    // Monthly report DTO
    public record MonthlyReportDto
    (
        decimal Spending, 
        List<string> CategoriesStatus, 
        List<Category> TopSpendingCategories, 
        List<Category> TopExceededCategories, 
        decimal? SpendingDynamics
    );

    public record CreateMonthlyReportDto
    (
        int Id,
        int UserId
    );
}
