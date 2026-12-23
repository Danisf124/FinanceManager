using FinanceManager.Data.DTO;

namespace FinanceManager.Services.ServicesInterfaces
{
    public interface IMonthlyReport
    {
        public List<MonthlyReportDto> GetAllReports();
        public MonthlyReportDto GetMonthlyReport(int id);
    }
}