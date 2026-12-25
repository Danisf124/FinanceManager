using FinanceManager.Data.DTO;
namespace FinanceManager.Services.ServicesInterfaces
{
    public interface IMonthlyReportService
    {
        public List<MonthlyReportDto> GetAllReports();
        public MonthlyReportDto? GetMonthlyReport(int id);
        public bool AddMonthlyReport(CreateMonthlyReportDto monthlyReport);
    }
}