using FinanceManager.Data.DTO;
namespace FinanceManager.Services.ServicesInterfaces
{
    public interface IMonthlyReportService
    {
        public MonthlyReportDto? CreateMonthlyReport(int UserId);
    }
}