using SILA.Web.Models.Entities;

namespace SILA.Web.Services.Interfaces;

/// <summary>
/// Service contract for managing organization profiles and public directories.
/// </summary>
public interface IOrganizationService
{
    /// <summary>
    /// Gets an organization by its primary key identifier.
    /// </summary>
    Task<Organization?> GetByIdAsync(int id);

    /// <summary>
    /// Gets an organization by its owner's ApplicationUser Id.
    /// </summary>
    Task<Organization?> GetByUserIdAsync(string userId);

    /// <summary>
    /// Updates profile information for an organization.
    /// </summary>
    Task<bool> UpdateProfileAsync(Organization organization);

    /// <summary>
    /// Retrieves a paginated list of verified factories for public browsing.
    /// </summary>
    Task<(IEnumerable<Organization> Items, int TotalCount)> GetFactoriesAsync(string? search = null, string? city = null, int page = 1, int pageSize = 10);

    /// <summary>
    /// Retrieves a paginated list of verified suppliers for public browsing.
    /// </summary>
    Task<(IEnumerable<Organization> Items, int TotalCount)> GetSuppliersAsync(string? search = null, string? city = null, int page = 1, int pageSize = 10);

    /// <summary>
    /// Checks whether an organization is verified by Admin (VerificationStatus == Verified).
    /// </summary>
    Task<bool> IsVerifiedAsync(int organizationId);
}

