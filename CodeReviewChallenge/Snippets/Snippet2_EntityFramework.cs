using CodeReviewChallenge.Models;

namespace CodeReviewChallenge.Snippets;

// ============================================================================
// SNIPPET 2: Entity Framework Query Performance
// ============================================================================
// Context: This service returns a paginated vendor list with addresses and
// contacts. Users complain the page takes 30+ seconds to load when there
// are ~50,000 vendors in the database.
//
// Task: Identify ALL performance issues, N+1 query problems, and
//       incorrect patterns. Suggest how you would rewrite this.
// ============================================================================

public class VendorService
{
    private readonly AppDbContext _context;

    public VendorService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<VendorListResponse> GetVendorsAsync(int page, int pageSize, string searchTerm)
    {
        var vendors = _context.Vendors.ToList();

        if (!string.IsNullOrEmpty(searchTerm))
        {
            vendors = vendors.Where(v =>
                v.CompanyName.ToLower().Contains(searchTerm.ToLower()) ||
                v.TaxId.ToLower().Contains(searchTerm.ToLower())
            ).ToList();
        }

        var totalCount = vendors.Count();

        var pagedVendors = vendors
            .OrderBy(v => v.CompanyName)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToList();

        var result = new List<VendorDto>();

        foreach (var vendor in pagedVendors)
        {
            var addresses = _context.Addresses
                .Where(a => a.VendorId == vendor.VendorId)
                .ToList();

            var contacts = _context.Contacts
                .Where(c => c.VendorId == vendor.VendorId)
                .ToList();

            result.Add(new VendorDto
            {
                VendorId = vendor.VendorId,
                CompanyName = vendor.CompanyName,
                TaxId = vendor.TaxId,
                PrimaryAddress = addresses.FirstOrDefault()?.FullAddress,
                ContactCount = contacts.Count(),
                IsActive = vendor.EndDate == null || vendor.EndDate > DateTime.Now
            });
        }

        return new VendorListResponse
        {
            Vendors = result,
            TotalCount = totalCount,
            Page = page,
            PageSize = pageSize
        };
    }
}
