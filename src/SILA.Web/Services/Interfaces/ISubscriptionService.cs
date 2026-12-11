using SILA.Web.Models.Entities;
using SILA.Web.Models.Enums;

namespace SILA.Web.Services.Interfaces;

public sealed record SubscriptionPlanDefinition(
    SubscriptionPlan Plan,
    string Code,
    decimal MonthlyPriceEgp,
    int? MaxActiveListings,
    int? MaxOpenManufacturingRequests,
    int SearchPriorityRank,
    bool HasProBadge);

public sealed record OrganizationQuotaSummary(
    int OrganizationId,
    OrganizationType OrganizationType,
    SubscriptionPlan EffectivePlan,
    DateTime? ExpiresAt,
    int UsedCount,
    int? LimitCount,
    bool IsLimitReached,
    SubscriptionUpgradeRequest? PendingRequest,
    IReadOnlyList<SubscriptionUpgradeRequest> RequestHistory);

public interface ISubscriptionService
{
    IReadOnlyList<SubscriptionPlanDefinition> GetPlans();
    SubscriptionPlan GetEffectivePlan(Organization organization);
    int? GetMaxActiveListings(SubscriptionPlan plan);
    int? GetMaxOpenManufacturingRequests(SubscriptionPlan plan);

    Task<OrganizationQuotaSummary?> GetOrganizationQuotaAsync(int organizationId);
    Task<SubscriptionUpgradeRequest> SubmitUpgradeRequestAsync(
        int organizationId,
        SubscriptionPlan requestedPlan,
        string paymentReference,
        string? note);

    Task<IReadOnlyList<SubscriptionUpgradeRequest>> GetPendingUpgradeRequestsAsync();
    Task<bool> ApproveUpgradeRequestAsync(int requestId, string? adminNote = null);
    Task<bool> RejectUpgradeRequestAsync(int requestId, string adminNote);
}
