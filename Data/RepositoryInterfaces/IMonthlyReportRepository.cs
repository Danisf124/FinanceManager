using FinanceManager.Models;

namespace FinanceManager.Data.RepositoryInterfaces
{
    public interface IMonthlyReportRepository
    {
        public MonthlyReport? GetById(int monthlyReportId);
        public List<MonthlyReport> GetAllReports();
        public void Add(MonthlyReport monthlyReport);
    }
}