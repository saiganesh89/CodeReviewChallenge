using Microsoft.EntityFrameworkCore;

namespace CodeReviewChallenge.Models;

// ============================================================
// Domain Models — DO NOT MODIFY THIS FILE
// These are provided for reference only.
// ============================================================

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Vendor> Vendors => Set<Vendor>();
    public DbSet<Address> Addresses => Set<Address>();
    public DbSet<Contact> Contacts => Set<Contact>();
    public DbSet<Employee> Employees => Set<Employee>();
    public DbSet<PayrollRecord> PayrollRecords => Set<PayrollRecord>();
    public DbSet<TrainingRecord> TrainingRecords => Set<TrainingRecord>();
    public DbSet<PerformanceReview> PerformanceReviews => Set<PerformanceReview>();
    public DbSet<Department> Departments => Set<Department>();
    public DbSet<Order> Orders => Set<Order>();
    public DbSet<OrderItem> OrderItems => Set<OrderItem>();
    public DbSet<TenantConfig> TenantConfigs => Set<TenantConfig>();
    public DbSet<InvoiceRecord> InvoiceRecords => Set<InvoiceRecord>();
}

public class Vendor
{
    public int VendorId { get; set; }
    public string CompanyName { get; set; } = string.Empty;
    public string TaxId { get; set; } = string.Empty;
    public DateTime? EndDate { get; set; }
    public List<Address> Addresses { get; set; } = new();
    public List<Contact> Contacts { get; set; } = new();
}

public class Address
{
    public int AddressId { get; set; }
    public int VendorId { get; set; }
    public string FullAddress { get; set; } = string.Empty;
}

public class Contact
{
    public int ContactId { get; set; }
    public int VendorId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
}

public class Employee
{
    public int EmployeeId { get; set; }
    public int CompanyId { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public DateTime HireDate { get; set; }
    public DateTime? TerminationDate { get; set; }
    public int DepartmentId { get; set; }
    public int? ManagerId { get; set; }
    public Department Department { get; set; } = null!;
    public Employee? Manager { get; set; }
    public List<PayrollRecord> PayrollRecords { get; set; } = new();
    public List<TrainingRecord> TrainingRecords { get; set; } = new();
    public List<PerformanceReview> PerformanceReviews { get; set; } = new();
}

public class PayrollRecord
{
    public int PayrollId { get; set; }
    public int EmployeeId { get; set; }
    public decimal AnnualSalary { get; set; }
    public DateTime EffectiveDate { get; set; }
}

public class TrainingRecord
{
    public int TrainingId { get; set; }
    public int EmployeeId { get; set; }
    public string CourseName { get; set; } = string.Empty;
    public DateTime CompletedDate { get; set; }
}

public class PerformanceReview
{
    public int ReviewId { get; set; }
    public int EmployeeId { get; set; }
    public int Rating { get; set; }
    public DateTime ReviewDate { get; set; }
}

public class Department
{
    public int DepartmentId { get; set; }
    public string Name { get; set; } = string.Empty;
}

public class Order
{
    public string OrderId { get; set; } = string.Empty;
    public List<OrderItem> Items { get; set; } = new();
}

public class OrderItem
{
    public int ItemId { get; set; }
    public string OrderId { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public int Quantity { get; set; }
}

public class TenantConfig
{
    public string TenantId { get; set; } = string.Empty;
    public string ConfigJson { get; set; } = string.Empty;
    public DateTime LastModified { get; set; }
}

public class InvoiceRecord
{
    public string InvoiceNumber { get; set; } = string.Empty;
    public int VendorId { get; set; }
    public decimal Amount { get; set; }
    public DateTime InvoiceDate { get; set; }
    public string? Description { get; set; }
}

// DTOs

public class VendorDto
{
    public int VendorId { get; set; }
    public string CompanyName { get; set; } = string.Empty;
    public string TaxId { get; set; } = string.Empty;
    public string? PrimaryAddress { get; set; }
    public int ContactCount { get; set; }
    public bool IsActive { get; set; }
}

public class VendorListResponse
{
    public List<VendorDto> Vendors { get; set; } = new();
    public int TotalCount { get; set; }
    public int Page { get; set; }
    public int PageSize { get; set; }
}

public class ImportResult
{
    public int SuccessCount { get; set; }
    public int DuplicateCount { get; set; }
    public int FailedCount { get; set; }
    public List<string> Errors { get; set; } = new();
}

public interface IConfigRepository
{
    Task<TenantConfig> GetConfigAsync(string tenantId);
}
