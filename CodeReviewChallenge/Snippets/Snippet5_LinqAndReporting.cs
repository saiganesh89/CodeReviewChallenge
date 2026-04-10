using System.Text;
using CodeReviewChallenge.Models;
using Microsoft.EntityFrameworkCore;

namespace CodeReviewChallenge.Snippets;

// ============================================================================
// SNIPPET 5: LINQ, String Handling, and Reporting
// ============================================================================
// Context: This service generates a CSV export of employee records. Users
// report that the export crashes on large datasets, produces incorrect
// output for some employees, and runs extremely slowly.
//
// Task: Identify ALL null reference risks, performance issues, memory
//       problems, data correctness bugs, and LINQ anti-patterns.
// ============================================================================

public class EmployeeReportService
{
    private readonly AppDbContext _context;

    public EmployeeReportService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<byte[]> GenerateEmployeeReportAsync(int companyId, string department)
    {
        var employees = await _context.Employees
            .Where(e => e.CompanyId == companyId)
            .Include(e => e.Department)
            .Include(e => e.Manager)
            .Include(e => e.PayrollRecords)
            .Include(e => e.TrainingRecords)
            .Include(e => e.PerformanceReviews)
            .ToListAsync();

        if (department != null)
        {
            employees = employees.Where(e => e.Department.Name == department).ToList();
        }

        var csv = "EmployeeId,Name,Department,Salary,ManagerName,HireDate,Status\n";

        foreach (var emp in employees)
        {
            var salary = emp.PayrollRecords
                .OrderByDescending(p => p.EffectiveDate)
                .First()
                .AnnualSalary;

            var managerName = emp.Manager.FirstName + " " + emp.Manager.LastName;

            var status = emp.TerminationDate == null ? "Active" : "Terminated";

            csv += $"{emp.EmployeeId}," +
                   $"{emp.FirstName} {emp.LastName}," +
                   $"{emp.Department.Name}," +
                   $"{salary}," +
                   $"{managerName}," +
                   $"{emp.HireDate.ToString("MM/dd/yyyy")}," +
                   $"{status}\n";
        }

        return Encoding.UTF8.GetBytes(csv);
    }

    public async Task<decimal> GetAverageSalaryAsync(int companyId)
    {
        var employees = await _context.Employees
            .Where(e => e.CompanyId == companyId)
            .ToListAsync();

        var totalSalary = 0;

        foreach (var emp in employees)
        {
            var payroll = _context.PayrollRecords
                .Where(p => p.EmployeeId == emp.EmployeeId)
                .OrderByDescending(p => p.EffectiveDate)
                .FirstOrDefault();

            totalSalary += (int)payroll.AnnualSalary;
        }

        return totalSalary / employees.Count;
    }
}
