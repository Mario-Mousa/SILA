using Microsoft.EntityFrameworkCore;
using SILA.Web.Data;
using SILA.Web.Models.Entities;
using SILA.Web.Models.Enums;
using SILA.Web.Services.Interfaces;

namespace SILA.Web.Services.Implementations;

public sealed class SubscriptionService : ISubscriptionService
{
    public const int FreeMaxActiveListings = 3;
    public const int FreeMaxOpenManufacturingRequests = 3;

    private static readonly IReadOnlyList<SubscriptionPlanDefinition> PlanCatalog =
    [
        new SubscriptionPlanDefinition(
            Plan: SubscriptionPlan.Free,
            Code: "Free",
            MonthlyPriceEgp: 0m,
            MaxActiveListings: FreeMaxActiveListings,
            MaxOpenManufacturingRequests: FreeMaxOpenManufacturingRequests,
            SearchPriorityRank: 1,
            HasProBadge: false),
        new SubscriptionPlanDefinition(
            Plan: SubscriptionPlan.Pro,
            Code: "Pro",
            MonthlyPriceEgp: 499m,
            MaxActiveListings: null,
            MaxOpenManufacturingRequests: null,
            SearchPriorityRank: 2,
            HasProBadge: true),
        new SubscriptionPlanDefinition(
            Plan: SubscriptionPlan.Enterprise,
            Code: "Enterprise",
            MonthlyPriceEgp: 1299m,
            MaxActiveListings: null,
            MaxOpenManufacturingRequests: null,
            SearchPriorityRank: 3,
            HasProBadge: true)
    ];

    private readonly ApplicationDbContext _context;
    private readonly INotificationService _notificationService;
    private readonly ILogger<SubscriptionService> _logger;

    public SubscriptionService(
        ApplicationDbContext context,
        INotificationService notificationService,
        ILogger<SubscriptionService> logger)
    {
        _context = context;
        _notificationService = notificationService;
        _logger = logger;
    }

    public IReadOnlyList<SubscriptionPlanDefinition> GetPlans() => PlanCatalog;

    public SubscriptionPlan GetEffectivePlan(Organization organization)
    {
        ArgumentNullException.ThrowIfNull(organization);

        if (organization.SubscriptionPlan == SubscriptionPlan.Free)
            return SubscriptionPlan.Free;

        if (organization.SubscriptionExpiresAt.HasValue && organization.SubscriptionExpiresAt.Value < DateTime.UtcNow)
            return SubscriptionPlan.Free;

        return organization.SubscriptionPlan;
    }

    public int? GetMaxActiveListings(SubscriptionPlan plan) =>
        plan == SubscriptionPlan.Free ? FreeMaxActiveListings : null;

    public int? GetMaxOpenManufacturingRequests(SubscriptionPlan plan) =>
        plan == SubscriptionPlan.Free ? FreeMaxOpenManufacturingRequests : null;

    public async Task<OrganizationQuotaSummary?> GetOrganizationQuotaAsync(int organizationId)
    {
        var org = await _context.Organizations
            .AsNoTracking()
            .FirstOrDefaultAsync(o => o.Id == organizationId);

        if (org is null)
            return null;

        var effectivePlan = GetEffectivePlan(org);
        int usedCount = 0;
        int? limitCount = null;

        if (org.Type == OrganizationType.Supplier)
        {
            usedCount = await _context.MaterialListings
                .AsNoTracking()
                .CountAsync(l => l.SupplierOrganizationId == organizationId && l.IsActive);
            limitCount = GetMaxActiveListings(effectivePlan);
        }
        else if (org.Type == OrganizationType.Brand)
        {
            usedCount = await _context.ManufacturingRequests
                .AsNoTracking()
                .CountAsync(r => r.BrandOrganizationId == organizationId &&
                                 (r.Status == ManufacturingRequestStatus.PendingApproval ||
                                  r.Status == ManufacturingRequestStatus.CounterOffered));
            limitCount = GetMaxOpenManufacturingRequests(effectivePlan);
        }

        var history = await _context.SubscriptionUpgradeRequests
            .AsNoTracking()
            .Where(r => r.OrganizationId == organizationId)
            .OrderByDescending(r => r.CreatedAt)
            .Take(10)
            .ToListAsync();

        var pending = history.FirstOrDefault(r => r.Status == SubscriptionUpgradeStatus.Pending);

        return new OrganizationQuotaSummary(
            OrganizationId: org.Id,
            OrganizationType: org.Type,
            EffectivePlan: effectivePlan,
            ExpiresAt: effectivePlan == SubscriptionPlan.Free ? null : org.SubscriptionExpiresAt,
            UsedCount: usedCount,
            LimitCount: limitCount,
            IsLimitReached: limitCount.HasValue && usedCount >= limitCount.Value,
            PendingRequest: pending,
            RequestHistory: history);
    }

    public async Task<SubscriptionUpgradeRequest> SubmitUpgradeRequestAsync(
        int organizationId,
        SubscriptionPlan requestedPlan,
        string paymentReference,
        string? note)
    {
        if (requestedPlan == SubscriptionPlan.Free)
            throw new ArgumentException("Please choose a paid tier (Pro or Enterprise) to upgrade.", nameof(requestedPlan));

        if (string.IsNullOrWhiteSpace(paymentReference))
            throw new ArgumentException("A transfer reference number is required.", nameof(paymentReference));

        var org = await _context.Organizations.FirstOrDefaultAsync(o => o.Id == organizationId)
            ?? throw new InvalidOperationException("Organization not found.");

        var effectivePlan = GetEffectivePlan(org);
        if (requestedPlan <= effectivePlan)
            throw new InvalidOperationException($"Your organization is already on the {effectivePlan} plan.");

        var hasPending = await _context.SubscriptionUpgradeRequests
            .AnyAsync(r => r.OrganizationId == organizationId && r.Status == SubscriptionUpgradeStatus.Pending);

        if (hasPending)
            throw new InvalidOperationException("You already have a pending upgrade request awaiting admin review.");

        var request = new SubscriptionUpgradeRequest
        {
            OrganizationId = organizationId,
            RequestedPlan = requestedPlan,
            Status = SubscriptionUpgradeStatus.Pending,
            PaymentReference = paymentReference.Trim(),
            Note = string.IsNullOrWhiteSpace(note) ? null : note.Trim(),
            CreatedAt = DateTime.UtcNow
        };

        _context.SubscriptionUpgradeRequests.Add(request);
        await _context.SaveChangesAsync();

        _logger.LogInformation("Organization {OrgId} submitted upgrade request #{RequestId} to {Plan}",
            organizationId, request.Id, requestedPlan);

        return request;
    }

    public async Task<IReadOnlyList<SubscriptionUpgradeRequest>> GetPendingUpgradeRequestsAsync()
    {
        return await _context.SubscriptionUpgradeRequests
            .AsNoTracking()
            .Include(r => r.Organization)
            .ThenInclude(o => o.OwnerUser)
            .Where(r => r.Status == SubscriptionUpgradeStatus.Pending)
            .OrderBy(r => r.CreatedAt)
            .ToListAsync();
    }

    public async Task<bool> ApproveUpgradeRequestAsync(int requestId, string? adminNote = null)
    {
        var request = await _context.SubscriptionUpgradeRequests
            .Include(r => r.Organization)
            .FirstOrDefaultAsync(r => r.Id == requestId);

        if (request is null || request.Status != SubscriptionUpgradeStatus.Pending)
            return false;

        request.Status = SubscriptionUpgradeStatus.Approved;
        request.AdminNote = string.IsNullOrWhiteSpace(adminNote) ? null : adminNote.Trim();
        request.ReviewedAt = DateTime.UtcNow;

        request.Organization.SubscriptionPlan = request.RequestedPlan;
        request.Organization.SubscriptionExpiresAt = DateTime.UtcNow.AddDays(30);
        request.Organization.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        await _notificationService.CreateNotificationAsync(
            request.Organization.OwnerUserId,
            $"Your subscription upgrade to {request.RequestedPlan} has been approved! Your new plan is active now.",
            "/Pricing");

        _logger.LogInformation("Approved upgrade request #{RequestId} for Org {OrgId} -> {Plan}",
            request.Id, request.OrganizationId, request.RequestedPlan);

        return true;
    }

    public async Task<bool> RejectUpgradeRequestAsync(int requestId, string adminNote)
    {
        if (string.IsNullOrWhiteSpace(adminNote))
            throw new ArgumentException("A feedback note is required when rejecting an upgrade request.", nameof(adminNote));

        var request = await _context.SubscriptionUpgradeRequests
            .Include(r => r.Organization)
            .FirstOrDefaultAsync(r => r.Id == requestId);

        if (request is null || request.Status != SubscriptionUpgradeStatus.Pending)
            return false;

        request.Status = SubscriptionUpgradeStatus.Rejected;
        request.AdminNote = adminNote.Trim();
        request.ReviewedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        await _notificationService.CreateNotificationAsync(
            request.Organization.OwnerUserId,
            $"Your {request.RequestedPlan} upgrade request was rejected: {request.AdminNote}",
            "/Pricing");

        _logger.LogInformation("Rejected upgrade request #{RequestId} for Org {OrgId}", request.Id, request.OrganizationId);

        return true;
    }
}
