using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SILA.Web.Models.Api;
using SILA.Web.Models.Entities;
using SILA.Web.Services.Interfaces;

namespace SILA.Web.Controllers.Api;

[ApiController]
[AllowAnonymous]
[Route("api/materials")]
[Produces("application/json")]
public sealed class MaterialsApiController : ControllerBase
{
    private readonly IMaterialListingService _listingService;

    public MaterialsApiController(IMaterialListingService listingService)
    {
        _listingService = listingService;
    }

    /// <summary>
    /// Lists active raw material listings from verified suppliers with optional search, category filter, and pagination.
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(PagedApiResponse<MaterialListingDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<PagedApiResponse<MaterialListingDto>>> GetAll(
        [FromQuery] string? search = null,
        [FromQuery] string? category = null,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 12)
    {
        var safePage = Math.Max(1, page);
        var safePageSize = Math.Clamp(pageSize, 1, 50);

        var (items, totalCount) = await _listingService.BrowseActiveListingsAsync(search, category, safePage, safePageSize);
        var dtoItems = items.Select(MapToDto).ToList();
        var totalPages = totalCount == 0 ? 1 : (int)Math.Ceiling((double)totalCount / safePageSize);

        return Ok(new PagedApiResponse<MaterialListingDto>(dtoItems, totalCount, safePage, safePageSize, totalPages));
    }

    /// <summary>
    /// Returns distinct active material categories.
    /// </summary>
    [HttpGet("categories")]
    [ProducesResponseType(typeof(IEnumerable<string>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<string>>> GetCategories()
    {
        var categories = await _listingService.GetCategoriesAsync();
        return Ok(categories);
    }

    /// <summary>
    /// Gets a single active material listing by its identifier.
    /// </summary>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(MaterialListingDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<MaterialListingDto>> GetById(int id)
    {
        var listing = await _listingService.GetByIdAsync(id);
        if (listing is null || !listing.IsActive)
        {
            return NotFound(new { message = $"Material listing #{id} was not found." });
        }

        return Ok(MapToDto(listing));
    }

    private static MaterialListingDto MapToDto(MaterialListing item) => new(
        Id: item.Id,
        Name: item.Name,
        Category: item.Category,
        Description: item.Description,
        Unit: item.Unit,
        UnitPrice: item.UnitPrice,
        Currency: "EGP",
        AvailableQuantity: item.AvailableQuantity,
        IsOutOfStock: item.AvailableQuantity <= 0,
        SupplierOrganizationId: item.SupplierOrganizationId,
        SupplierName: item.SupplierOrganization?.Name ?? string.Empty,
        SupplierPlan: item.SupplierOrganization?.SubscriptionPlan.ToString() ?? "Free",
        SupplierCity: item.SupplierOrganization?.City,
        CreatedAt: item.CreatedAt);
}
