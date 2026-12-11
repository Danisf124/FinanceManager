using FinanceManager.Data;

namespace FinanceManager.Data
{   

    // User DTO
    public record UserDto(string Name, List<WalletDto> Wallets);
    public record CreateUserDto(string Name, int Id);
    
    // Wallet DTo
    public record WalletDto(string Title, decimal TotalMoney, List<CategoryDto> Categories);
    public record CreateWalletDto(string Title, int UserId, decimal TotalMoney, int Id );

    // Category DTO
    public record CategoryDto(
        string Title,
        decimal? CategoryLimit,
        decimal SpentAmount,
        decimal? RemainingAmount,
        decimal? ExceededByAmount,
        decimal? UsagePercentage,
        string CategoryLimitStatus
        );
    public record CreateCategoryDto(string Title, int WalletId, int Id, decimal? CategoryLimit);
}
