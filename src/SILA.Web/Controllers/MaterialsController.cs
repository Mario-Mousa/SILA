using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SILA.Web.Data;
using SILA.Web.Models.Entities;
using SILA.Web.Models.Enums;
using SILA.Web.Models.Materials;

namespace SILA.Web.Controllers;

public class MaterialsController : Controller
{
    private const int PageSize = 12;
    private readonly ApplicationDbContext _context;

    public MaterialsController(ApplicationDbContext context) => _context = context;

    [HttpGet]
    public async Task<IActionResult> Index(string? search, string? category, int page = 1)
    {
        page = Math.Clamp(page, 1, int.MaxValue / PageSize);
        search = string.IsNullOrWhiteSpace(search) ? null : search.Trim();
        category = string.IsNullOrWhiteSpace(category) ? null : category.Trim();

        var query = _context.MaterialListings.AsNoTracking()
            .Where(listing => listing.IsActive && listing.SupplierOrganization.VerificationStatus == VerificationStatus.Verified);
        if (search is not null)
            query = query.Where(listing => listing.Name.Contains(search)
                || (listing.Description != null && listing.Description.Contains(search)));
        if (category is not null)
            query = query.Where(listing => listing.Category == category);

        var totalCount = await query.CountAsync();
        var listings = await query
            .OrderBy(listing => listing.Name)
            .Skip((page - 1) * PageSize)
            .Take(PageSize)
            .Select(listing => new MaterialListingCard
            {
                Id = listing.Id,
                Name = listing.Name,
                Category = listing.Category,
                Description = listing.Description,
                Unit = listing.Unit,
                UnitPrice = listing.UnitPrice,
                AvailableQuantity = listing.AvailableQuantity,
                SupplierName = listing.SupplierOrganization.Name
            })
            .ToListAsync();

        ViewData["Search"] = search;
        ViewData["Category"] = category;
        ViewData["Page"] = page;
        ViewData["PageCount"] = Math.Max(1, (int)Math.Ceiling(totalCount / (double)PageSize));
        ViewData["TotalCount"] = totalCount;
        ViewData["Categories"] = await _context.MaterialListings.AsNoTracking()
            .Where(listing => listing.IsActive && listing.SupplierOrganization.VerificationStatus == VerificationStatus.Verified)
            .Select(listing => listing.Category)
            .Distinct()
            .OrderBy(value => value)
            .ToListAsync();

        return View(listings);
    }

    [Authorize(Roles = "Supplier")]
    [HttpGet]
    public async Task<IActionResult> Manage()
    {
        var supplier = await GetCurrentSupplierAsync();
        if (supplier is null)
            return Forbid();

        var listings = await _context.MaterialListings.AsNoTracking()
            .Where(listing => listing.SupplierOrganizationId == supplier.Id)
            .OrderByDescending(listing => listing.CreatedAt)
            .ToListAsync();
        ViewData["IsVerified"] = supplier.VerificationStatus == VerificationStatus.Verified;
        return View(listings);
    }

    [Authorize(Roles = "Supplier")]
    [HttpGet]
    public async Task<IActionResult> Create()
    {
        if (await GetCurrentSupplierAsync() is null)
            return Forbid();
        return View(new MaterialListingInputModel());
    }

    [Authorize(Roles = "Supplier")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(MaterialListingInputModel model)
    {
        var supplier = await GetCurrentSupplierAsync();
        if (supplier is null)
            return Forbid();
        if (!ModelState.IsValid)
            return View(model);

        _context.MaterialListings.Add(new MaterialListing
        {
            SupplierOrganizationId = supplier.Id,
            Name = model.Name.Trim(),
            Category = model.Category.Trim(),
            Description = string.IsNullOrWhiteSpace(model.Description) ? null : model.Description.Trim(),
            Unit = model.Unit.Trim(),
            UnitPrice = model.UnitPrice,
            AvailableQuantity = model.AvailableQuantity,
            IsActive = true
        });
        await _context.SaveChangesAsync();
        TempData["Notice"] = "Material listing created.";
        return RedirectToAction(nameof(Manage));
    }

    [Authorize(Roles = "Supplier")]
    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var supplier = await GetCurrentSupplierAsync();
        if (supplier is null)
            return Forbid();

        var listing = await _context.MaterialListings.AsNoTracking()
            .SingleOrDefaultAsync(item => item.Id == id && item.SupplierOrganizationId == supplier.Id);
        if (listing is null)
            return NotFound();

        return View(new MaterialListingInputModel
        {
            Id = listing.Id,
            Name = listing.Name,
            Category = listing.Category,
            Description = listing.Description,
            Unit = listing.Unit,
            UnitPrice = listing.UnitPrice,
            AvailableQuantity = listing.AvailableQuantity
        });
    }

    [Authorize(Roles = "Supplier")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, MaterialListingInputModel model)
    {
        var supplier = await GetCurrentSupplierAsync();
        if (supplier is null)
            return Forbid();
        if (id != model.Id)
            return BadRequest();
        if (!ModelState.IsValid)
            return View(model);

        var listing = await _context.MaterialListings
            .SingleOrDefaultAsync(item => item.Id == id && item.SupplierOrganizationId == supplier.Id);
        if (listing is null)
            return NotFound();

        listing.Name = model.Name.Trim();
        listing.Category = model.Category.Trim();
        listing.Description = string.IsNullOrWhiteSpace(model.Description) ? null : model.Description.Trim();
        listing.Unit = model.Unit.Trim();
        listing.UnitPrice = model.UnitPrice;
        listing.AvailableQuantity = model.AvailableQuantity;
        listing.UpdatedAt = DateTime.UtcNow;
        await _context.SaveChangesAsync();

        TempData["Notice"] = "Material listing updated.";
        return RedirectToAction(nameof(Manage));
    }

    [Authorize(Roles = "Supplier")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Deactivate(int id)
    {
        var supplier = await GetCurrentSupplierAsync();
        if (supplier is null)
            return Forbid();

        var listing = await _context.MaterialListings
            .SingleOrDefaultAsync(item => item.Id == id && item.SupplierOrganizationId == supplier.Id);
        if (listing is null)
            return NotFound();

        listing.IsActive = false;
        listing.UpdatedAt = DateTime.UtcNow;
        await _context.SaveChangesAsync();
        TempData["Notice"] = "Material listing deactivated.";
        return RedirectToAction(nameof(Manage));
    }

    private Task<Organization?> GetCurrentSupplierAsync()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (userId is null)
            return Task.FromResult<Organization?>(null);

        return _context.Organizations.SingleOrDefaultAsync(organization =>
            organization.OwnerUserId == userId && organization.Type == OrganizationType.Supplier);
    }
}

public class MaterialListingCard
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string Unit { get; set; } = string.Empty;
    public decimal UnitPrice { get; set; }
    public int AvailableQuantity { get; set; }
    public string SupplierName { get; set; } = string.Empty;
}
