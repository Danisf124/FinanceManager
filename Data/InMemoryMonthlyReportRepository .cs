using FinanceManager.Data.RepositoryInterfaces;
using FinanceManager.Models;

namespace FinanceManager.Data
{
    public class InMemoryMonthlyReportRepository : IMonthlyReportRepository
    {
        private List<MonthlyReport> _monthlyReports = new List<MonthlyReport>();

        public List<MonthlyReport> GetAllReports() => _monthlyReports; 

        public MonthlyReport? GetById(int monthlyReportId)
        {
            var report = _monthlyReports.FirstOrDefault(m => m.Id == monthlyReportId);
            return report;
        }

        public void Add(MonthlyReport monthlyReport)
        {
            _monthlyReports.Add(monthlyReport);
        }

    }
}