using FinanceManager.Data.DTO;
using FinanceManager.Data.RepositoryInterfaces;
using FinanceManager.Models;
namespace FinanceManager.Services.ServicesInterfaces
{
    public class MonthlyReportService : IMonthlyReportService
    {
        IMonthlyReportRepository _reports;
        IUserRepository _users;

        public MonthlyReportService(IMonthlyReportRepository reports, IUserRepository users)
        {
            _reports = reports;
            _users = users;
        }

        public List<MonthlyReportDto> GetAllReports()
        {
            List<MonthlyReportDto> monthlyReportDtos  = new List<MonthlyReportDto>();
            foreach(var report in _reports.GetAll())
            {
                monthlyReportDtos.Add(new MonthlyReportDto(report.Spending, report.CategoriesStatus, report.TopSpendingCategories, report.TopExceededCategories, report.SpendingDynamics));
            }
            return monthlyReportDtos;
        }

        public MonthlyReportDto? GetMonthlyReport(int id)
        {
            var report = _reports.GetById(id);
            if(report == null)
                return null;
            return new MonthlyReportDto(report.Spending, report.CategoriesStatus, report.TopSpendingCategories, report.TopExceededCategories, report.SpendingDynamics);
            
        }
        public bool AddMonthlyReport(CreateMonthlyReportDto monthlyReport)
        {
            
        }
    }
}