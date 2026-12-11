namespace SILA.Web.Models.Api;

public sealed record HealthStatusDto(
    string Status,
    string Database,
    DateTime TimestampUtc,
    string Environment);

public sealed record PagedApiResponse<T>(
    IReadOnlyList<T> Items,
    int TotalCount,
    int Page,
    int PageSize,
    int TotalPages);

public sealed record SubscriptionPlanDto(
    string Plan,
    decimal MonthlyPriceEgp,
    string Currency,
    int? MaxActiveListings,
    int? MaxOpenManufacturingRequests,
    int SearchPriorityRank,
    bool HasProBadge);

public sealed record MaterialListingDto(
    int Id,
    string Name,
    string Category,
    string? Description,
    string Unit,
    decimal UnitPrice,
    string Currency,
    int AvailableQuantity,
    bool IsOutOfStock,
    int SupplierOrganizationId,
    string SupplierName,
    string SupplierPlan,
    string? SupplierCity,
    DateTime CreatedAt);

public sealed record OrganizationSummaryDto(
    int Id,
    string Name,
    string Type,
    string City,
    string? Description,
    string? Address,
    string ContactPhone,
    string VerificationStatus,
    string SubscriptionPlan,
    DateTime CreatedAt);
