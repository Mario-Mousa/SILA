// ═══════════ HANDOFF ═══════════════════════════════════
// Task:        T1.2 | Owner: P1 | Status: DONE
// What exists: Empty service shell for MaterialListing CRUD and catalog search
// What is left: Add row-version-aware conflict handling if the edit workflow requires it
// Depends on:  T1.1 (MaterialListing entity, ApplicationDbContext)
// Used by:     T3.1, T3.2, MaterialsController
// How to test: Build project and exercise catalog and supplier listing workflows
// Notes:       P3 owns implementation in T3.1
// ═══════════════════════════════════════════════════════

using SILA.Web.Data;
using SILA.Web.Models.Entities;
using SILA.Web.Models.Enums;
using SILA.Web.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace SILA.Web.Services.Implementations;

public class MaterialListingService : IMaterialListingService
{
    private readonly ApplicationDbContext _context;

    public MaterialListingService(ApplicationDbContext context)
    {
        _context = context;
    }

    public Task<MaterialListing?> GetByIdAsync(int id) =>
        _context.MaterialListings.AsNoTracking().Include(item => item.SupplierOrganization)
            .SingleOrDefaultAsync(item => item.Id == id);

    public async Task<MaterialListing> CreateListingAsync(MaterialListing listing)
    {
        var supplier = await _context.Organizations.SingleOrDefaultAsync(organization =>
            organization.Id == listing.SupplierOrganizationId
            && organization.Type == OrganizationType.Supplier
            && organization.VerificationStatus == VerificationStatus.Verified);
        if (supplier is null)
            throw new InvalidOperationException("Only verified supplier businesses can publish material listings.");
        if (listing.UnitPrice <= 0 || listing.AvailableQuantity < 0)
            throw new ArgumentOutOfRangeException(nameof(listing), "Price must be positive and stock cannot be negative.");

        listing.SupplierOrganization = supplier;
        listing.Name = listing.Name.Trim();
        listing.Category = listing.Category.Trim();
        listing.Unit = listing.Unit.Trim();
        listing.Description = string.IsNullOrWhiteSpace(listing.Description) ? null : listing.Description.Trim();
        _context.MaterialListings.Add(listing);
        await _context.SaveChangesAsync();
        return listing;
    }

    public async Task<bool> UpdateListingAsync(MaterialListing listing)
    {
        var existing = await _context.MaterialListings.SingleOrDefaultAsync(item =>
            item.Id == listing.Id && item.SupplierOrganizationId == listing.SupplierOrganizationId);
        if (existing is null)
            return false;

        existing.Name = listing.Name.Trim();
        existing.Category = listing.Category.Trim();
        existing.Description = string.IsNullOrWhiteSpace(listing.Description) ? null : listing.Description.Trim();
        existing.Unit = listing.Unit.Trim();
        existing.UnitPrice = listing.UnitPrice;
        existing.AvailableQuantity = listing.AvailableQuantity;
        existing.UpdatedAt = DateTime.UtcNow;
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeactivateListingAsync(int id, int supplierOrgId)
    {
        var listing = await _context.MaterialListings.SingleOrDefaultAsync(item =>
            item.Id == id && item.SupplierOrganizationId == supplierOrgId);
        if (listing is null)
            return false;

        listing.IsActive = false;
        listing.UpdatedAt = DateTime.UtcNow;
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<IEnumerable<MaterialListing>> GetSupplierListingsAsync(int supplierOrgId) =>
        await _context.MaterialListings.AsNoTracking().Where(item => item.SupplierOrganizationId == supplierOrgId)
            .OrderByDescending(item => item.CreatedAt).ToListAsync();

    public async Task<(IEnumerable<MaterialListing> Items, int TotalCount)> BrowseActiveListingsAsync(
        string? search = null,
        string? category = null,
        int page = 1,
        int pageSize = 12)
    {
        page = Math.Clamp(page, 1, int.MaxValue / Math.Max(1, pageSize));
        pageSize = Math.Clamp(pageSize, 1, 100);
        var query = _context.MaterialListings.AsNoTracking()
            .Include(item => item.SupplierOrganization)
            .Where(item => item.IsActive && item.SupplierOrganization.VerificationStatus == VerificationStatus.Verified);
        if (!string.IsNullOrWhiteSpace(search))
        {
            var keyword = search.Trim();
            query = query.Where(item => item.Name.Contains(keyword)
                || (item.Description != null && item.Description.Contains(keyword)));
        }
        if (!string.IsNullOrWhiteSpace(category))
            query = query.Where(item => item.Category == category.Trim());

        var total = await query.CountAsync();
        var items = await query.OrderBy(item => item.Name).Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();
        return (items, total);
    }

    public async Task<IEnumerable<string>> GetCategoriesAsync() =>
        await _context.MaterialListings.AsNoTracking()
            .Where(item => item.IsActive && item.SupplierOrganization.VerificationStatus == VerificationStatus.Verified)
            .Select(item => item.Category).Distinct().OrderBy(category => category).ToListAsync();
}

