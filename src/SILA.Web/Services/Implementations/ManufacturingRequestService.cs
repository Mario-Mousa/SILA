using System.Data;
using Microsoft.EntityFrameworkCore;
using SILA.Web.Data;
using SILA.Web.Models.Entities;
using SILA.Web.Models.Enums;
using SILA.Web.Services.Interfaces;

namespace SILA.Web.Services.Implementations;

public class ManufacturingRequestService : IManufacturingRequestService
{
    private readonly ApplicationDbContext _context;

    public ManufacturingRequestService(ApplicationDbContext context) => _context = context;

    public async Task<ManufacturingRequest> CreateRequestAsync(
        int brandOrgId, int factoryOrgId, string productType, string designSpecification,
        string materialDescription, int quantity, decimal initialOfferPrice,
        string? attachmentPath = null, string? notes = null, string actorUserId = "")
    {
        if (quantity <= 0 || initialOfferPrice <= 0)
            throw new ArgumentOutOfRangeException(nameof(quantity), "Quantity and unit price must be positive.");
        if (string.IsNullOrWhiteSpace(actorUserId))
            throw new ArgumentException("An authenticated actor is required.", nameof(actorUserId));

        var brand = await _context.Organizations.SingleOrDefaultAsync(organization =>
            organization.Id == brandOrgId && organization.Type == OrganizationType.Brand);
        var factory = await _context.Organizations.SingleOrDefaultAsync(organization =>
            organization.Id == factoryOrgId && organization.Type == OrganizationType.Factory
            && organization.VerificationStatus == VerificationStatus.Verified);
        if (brand is null || factory is null)
            throw new InvalidOperationException("Choose a brand account and a verified factory.");

        var request = new ManufacturingRequest
        {
            BrandOrganizationId = brandOrgId,
            FactoryOrganizationId = factoryOrgId,
            ProductType = productType.Trim(),
            DesignSpecification = designSpecification.Trim(),
            MaterialDescription = materialDescription.Trim(),
            Quantity = quantity,
            CurrentOfferPrice = initialOfferPrice,
            AttachmentPath = attachmentPath,
            Notes = string.IsNullOrWhiteSpace(notes) ? null : notes.Trim(),
            Status = ManufacturingRequestStatus.PendingApproval,
            Offers =
            {
                new RequestOffer
                {
                    OfferedByOrganizationId = brandOrgId,
                    UnitPrice = initialOfferPrice,
                    Note = "Initial target price from the brand.",
                    RoundNumber = 1
                }
            }
        };

        await using var transaction = await _context.Database.BeginTransactionAsync(IsolationLevel.Serializable);
        _context.ManufacturingRequests.Add(request);
        await _context.SaveChangesAsync();
        await AddHistoryAsync(request, null, request.Status, actorUserId, "Request submitted to factory.");
        await _context.SaveChangesAsync();
        await transaction.CommitAsync();
        return request;
    }

    public Task<ManufacturingRequest?> GetByIdAsync(int requestId) =>
        _context.ManufacturingRequests.AsNoTracking()
            .Include(request => request.BrandOrganization)
            .Include(request => request.FactoryOrganization)
            .Include(request => request.Offers).ThenInclude(offer => offer.OfferedByOrganization)
            .SingleOrDefaultAsync(request => request.Id == requestId);

    public async Task<IEnumerable<ManufacturingRequest>> GetRequestsByBrandAsync(int brandOrgId, ManufacturingRequestStatus? status = null)
    {
        var query = _context.ManufacturingRequests.AsNoTracking()
            .Include(request => request.FactoryOrganization)
            .Where(request => request.BrandOrganizationId == brandOrgId);
        if (status is not null)
            query = query.Where(request => request.Status == status.Value);
        return await query.OrderByDescending(request => request.CreatedAt).ToListAsync();
    }

    public async Task<IEnumerable<ManufacturingRequest>> GetRequestsByFactoryAsync(int factoryOrgId, ManufacturingRequestStatus? status = null)
    {
        var query = _context.ManufacturingRequests.AsNoTracking()
            .Include(request => request.BrandOrganization)
            .Where(request => request.FactoryOrganizationId == factoryOrgId);
        if (status is not null)
            query = query.Where(request => request.Status == status.Value);
        return await query.OrderByDescending(request => request.CreatedAt).ToListAsync();
    }

    public Task<bool> AcceptRequestAsync(int requestId, int organizationId, string actorUserId, string? note = null) =>
        TransitionAsync(requestId, organizationId, actorUserId, note, accept: true);

    public Task<bool> RejectRequestAsync(int requestId, int organizationId, string actorUserId, string? note = null) =>
        TransitionAsync(requestId, organizationId, actorUserId, note, accept: false);

    public async Task<bool> CounterOfferAsync(int requestId, int factoryOrgId, string actorUserId, decimal counterOfferPrice, string note)
    {
        if (counterOfferPrice <= 0 || string.IsNullOrWhiteSpace(actorUserId))
            return false;

        await using var transaction = await _context.Database.BeginTransactionAsync(IsolationLevel.Serializable);
        var request = await _context.ManufacturingRequests.SingleOrDefaultAsync(item => item.Id == requestId
            && item.FactoryOrganizationId == factoryOrgId
            && item.Status == ManufacturingRequestStatus.PendingApproval);
        if (request is null)
            return false;

        request.Status = ManufacturingRequestStatus.CounterOffered;
        request.CurrentOfferPrice = counterOfferPrice;
        request.UpdatedAt = DateTime.UtcNow;
        _context.RequestOffers.Add(await NewOfferAsync(request, factoryOrgId, counterOfferPrice, note));
        await AddHistoryAsync(request, ManufacturingRequestStatus.PendingApproval, request.Status, actorUserId, note);
        await _context.SaveChangesAsync();
        await transaction.CommitAsync();
        return true;
    }

    public async Task<bool> ReviseOfferAsync(int requestId, int brandOrgId, string actorUserId, decimal revisedPrice, string note)
    {
        if (revisedPrice <= 0 || string.IsNullOrWhiteSpace(actorUserId))
            return false;

        await using var transaction = await _context.Database.BeginTransactionAsync(IsolationLevel.Serializable);
        var request = await _context.ManufacturingRequests.SingleOrDefaultAsync(item => item.Id == requestId
            && item.BrandOrganizationId == brandOrgId
            && item.Status == ManufacturingRequestStatus.CounterOffered);
        if (request is null)
            return false;

        request.Status = ManufacturingRequestStatus.PendingApproval;
        request.CurrentOfferPrice = revisedPrice;
        request.UpdatedAt = DateTime.UtcNow;
        _context.RequestOffers.Add(await NewOfferAsync(request, brandOrgId, revisedPrice, note));
        await AddHistoryAsync(request, ManufacturingRequestStatus.CounterOffered, request.Status, actorUserId, note);
        await _context.SaveChangesAsync();
        await transaction.CommitAsync();
        return true;
    }

    public async Task<bool> CancelRequestAsync(int requestId, int brandOrgId, string actorUserId)
    {
        await using var transaction = await _context.Database.BeginTransactionAsync(IsolationLevel.Serializable);
        var request = await _context.ManufacturingRequests.SingleOrDefaultAsync(item => item.Id == requestId
            && item.BrandOrganizationId == brandOrgId
            && (item.Status == ManufacturingRequestStatus.PendingApproval
                || item.Status == ManufacturingRequestStatus.CounterOffered));
        if (request is null)
            return false;

        var previous = request.Status;
        request.Status = ManufacturingRequestStatus.Cancelled;
        request.UpdatedAt = DateTime.UtcNow;
        await AddHistoryAsync(request, previous, request.Status, actorUserId, "Cancelled by the brand.");
        await _context.SaveChangesAsync();
        await transaction.CommitAsync();
        return true;
    }

    public async Task<IEnumerable<RequestOffer>> GetOfferHistoryAsync(int requestId) =>
        await _context.RequestOffers.AsNoTracking()
            .Include(offer => offer.OfferedByOrganization)
            .Where(offer => offer.ManufacturingRequestId == requestId)
            .OrderBy(offer => offer.RoundNumber)
            .ToListAsync();

    private async Task<bool> TransitionAsync(int requestId, int organizationId, string actorUserId, string? note, bool accept)
    {
        if (string.IsNullOrWhiteSpace(actorUserId))
            return false;

        await using var transaction = await _context.Database.BeginTransactionAsync(IsolationLevel.Serializable);
        var request = await _context.ManufacturingRequests.SingleOrDefaultAsync(item => item.Id == requestId);
        if (request is null)
            return false;

        var isFactoryAcceptingInitialOffer = request.FactoryOrganizationId == organizationId
            && request.Status == ManufacturingRequestStatus.PendingApproval;
        var isBrandRespondingToCounter = request.BrandOrganizationId == organizationId
            && request.Status == ManufacturingRequestStatus.CounterOffered;
        if (!isFactoryAcceptingInitialOffer && !isBrandRespondingToCounter)
            return false;

        var previous = request.Status;
        request.Status = accept ? ManufacturingRequestStatus.Accepted : ManufacturingRequestStatus.Rejected;
        request.DecisionNote = string.IsNullOrWhiteSpace(note) ? null : note.Trim();
        request.UpdatedAt = DateTime.UtcNow;
        await AddHistoryAsync(request, previous, request.Status, actorUserId, request.DecisionNote);
        await _context.SaveChangesAsync();
        await transaction.CommitAsync();
        return true;
    }

    private async Task<RequestOffer> NewOfferAsync(ManufacturingRequest request, int organizationId, decimal price, string note)
    {
        var round = await _context.RequestOffers.Where(offer => offer.ManufacturingRequestId == request.Id)
            .Select(offer => (int?)offer.RoundNumber).MaxAsync() ?? 0;
        return new RequestOffer
        {
            ManufacturingRequestId = request.Id,
            OfferedByOrganizationId = organizationId,
            UnitPrice = price,
            Note = string.IsNullOrWhiteSpace(note) ? null : note.Trim(),
            RoundNumber = round + 1
        };
    }

    private Task AddHistoryAsync(ManufacturingRequest request, ManufacturingRequestStatus? from,
        ManufacturingRequestStatus to, string actorUserId, string? note)
    {
        _context.StatusHistories.Add(new StatusHistory
        {
            RecordType = StatusRecordType.Request,
            RecordId = request.Id,
            FromStatus = from?.ToString() ?? "None",
            ToStatus = to.ToString(),
            ChangedByUserId = actorUserId,
            Note = note,
            ChangedAt = DateTime.UtcNow
        });
        return Task.CompletedTask;
    }
}
