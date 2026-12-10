using FinanceManager.Models;

namespace FinanceManager.Data
{   
    public enum LimitStatus
    {
        NoLimit,
        WithinLimit,
        Warning,
        Exceeded
    }
    // User DTO
    public record UserDto(string Name, List<WalletDto> Wallets);
    public record CreateUserDto(string Name, int Id);
    
    // Wallet DTo
    public record WalletDto(string Title, decimal TotalMoney, List<Category> Categories);
    public record CreateWalletDto(string Title, int UserId, decimal TotalMoney, int Id );

    // Category DTO
    public record CategoryDto(
        string Title,
        decimal? CategoryLimit,
        decimal SpentAmount,
        decimal? RemainingAmount,
        decimal? ExceededByAmount,
        decimal? UsagePercentage,
        LimitStatus CategoryLimitStatus
        );
    public record CreateCategoryRecord(string Title, int WalletId, int Id);
}
