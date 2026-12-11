using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SILA.Web.Models.Api;
using SILA.Web.Models.Entities;
using SILA.Web.Models.Enums;
using SILA.Web.Services.Interfaces;

namespace SILA.Web.Controllers.Api;

[ApiController]
[AllowAnonymous]
[Route("api")]
[Produces("application/json")]
public sealed class DirectoryApiController : ControllerBase
{
    private readonly IOrganizationService _organizationService;

    public DirectoryApiController(IOrganizationService organizationService)
    {
        _organizationService = organizationService;
    }

    /// <summary>
    /// Lists verified raw material suppliers with optional search, city filter, and pagination.
    /// </summary>
    [HttpGet("suppliers")]
    [ProducesResponseType(typeof(PagedApiResponse<OrganizationSummaryDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<PagedApiResponse<OrganizationSummaryDto>>> GetSuppliers(
        [FromQuery] string? search = null,
        [FromQuery] string? city = null,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10)
    {
        var safePage = Math.Max(1, page);
        var safePageSize = Math.Clamp(pageSize, 1, 50);

        var (items, totalCount) = await _organizationService.GetSuppliersAsync(search, city, safePage, safePageSize);
        var dtoItems = items.Select(MapToDto).ToList();
        var totalPages = totalCount == 0 ? 1 : (int)Math.Ceiling((double)totalCount / safePageSize);

        return Ok(new PagedApiResponse<OrganizationSummaryDto>(dtoItems, totalCount, safePage, safePageSize, totalPages));
    }

    /// <summary>
    /// Gets a single verified supplier organization by ID.
    /// </summary>
    [HttpGet("suppliers/{id:int}")]
    [ProducesResponseType(typeof(OrganizationSummaryDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<OrganizationSummaryDto>> GetSupplierById(int id)
    {
        var org = await _organizationService.GetByIdAsync(id);
        if (org is null || org.Type != OrganizationType.Supplier || org.VerificationStatus != VerificationStatus.Verified)
        {
            return NotFound(new { message = $"Verified supplier #{id} was not found." });
        }

        return Ok(MapToDto(org));
    }

    /// <summary>
    /// Lists verified garment manufacturing factories with optional search, city filter, and pagination.
    /// </summary>
    [HttpGet("factories")]
    [ProducesResponseType(typeof(PagedApiResponse<OrganizationSummaryDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<PagedApiResponse<OrganizationSummaryDto>>> GetFactories(
        [FromQuery] string? search = null,
        [FromQuery] string? city = null,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10)
    {
        var safePage = Math.Max(1, page);
        var safePageSize = Math.Clamp(pageSize, 1, 50);

        var (items, totalCount) = await _organizationService.GetFactoriesAsync(search, city, safePage, safePageSize);
        var dtoItems = items.Select(MapToDto).ToList();
        var totalPages = totalCount == 0 ? 1 : (int)Math.Ceiling((double)totalCount / safePageSize);

        return Ok(new PagedApiResponse<OrganizationSummaryDto>(dtoItems, totalCount, safePage, safePageSize, totalPages));
    }

    /// <summary>
    /// Gets a single verified factory organization by ID.
    /// </summary>
    [HttpGet("factories/{id:int}")]
    [ProducesResponseType(typeof(OrganizationSummaryDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<OrganizationSummaryDto>> GetFactoryById(int id)
    {
        var org = await _organizationService.GetByIdAsync(id);
        if (org is null || org.Type != OrganizationType.Factory || org.VerificationStatus != VerificationStatus.Verified)
        {
            return NotFound(new { message = $"Verified factory #{id} was not found." });
        }

        return Ok(MapToDto(org));
    }

    private static OrganizationSummaryDto MapToDto(Organization org) => new(
        Id: org.Id,
        Name: org.Name,
        Type: org.Type.ToString(),
        City: org.City,
        Description: org.Description,
        Address: org.Address,
        ContactPhone: org.ContactPhone,
        VerificationStatus: org.VerificationStatus.ToString(),
        SubscriptionPlan: org.SubscriptionPlan.ToString(),
        CreatedAt: org.CreatedAt);
}
