using FinanceManager.Models;

namespace FinanceManager.Data
{
    public interface IMonthlyReportRepository
    {
        public MonthlyReport? GetById(int monthlyReportId);
        public List<MonthlyReport> GetAllReports();
        public void Add(MonthlyReport monthlyReport);
    }
}