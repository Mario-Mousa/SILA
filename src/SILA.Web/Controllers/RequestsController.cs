using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using SILA.Web.Data;
using SILA.Web.Models.Entities;
using SILA.Web.Models.Enums;
using SILA.Web.Models.Requests;
using SILA.Web.Services.Exceptions;
using SILA.Web.Services.Interfaces;
using SILA.Web.Services.Localization;

namespace SILA.Web.Controllers;

[Authorize(Roles = "Brand,Factory")]
public class RequestsController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly IManufacturingRequestService _requestService;
    private readonly IAppLocalizer _L;

    public RequestsController(
        ApplicationDbContext context,
        IManufacturingRequestService requestService,
        IAppLocalizer? localizer = null)
    {
        _context = context;
        _requestService = requestService;
        _L = localizer ?? NullAppLocalizer.Instance;
    }

    [HttpGet]
    public async Task<IActionResult> Index(ManufacturingRequestStatus? status = null)
    {
        var organization = await GetCurrentOrganizationAsync();
        if (organization is null)
            return Forbid();

        var requests = organization.Type == OrganizationType.Brand
            ? await _requestService.GetRequestsByBrandAsync(organization.Id, status)
            : await _requestService.GetRequestsByFactoryAsync(organization.Id, status);

        ViewData["Status"] = status;
        ViewData["OrganizationType"] = organization.Type;
        return View(requests);
    }

    [Authorize(Roles = "Brand")]
    [HttpGet]
    public async Task<IActionResult> Create()
    {
        if (await GetCurrentOrganizationAsync(OrganizationType.Brand) is null)
            return Forbid();

        var model = new CreateManufacturingRequestViewModel();
        await PopulateFactoriesAsync(model);
        return View(model);
    }

    [Authorize(Roles = "Brand")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CreateManufacturingRequestViewModel model)
    {
        var brand = await GetCurrentOrganizationAsync(OrganizationType.Brand);
        if (brand is null)
            return Forbid();

        if (!ModelState.IsValid)
        {
            await PopulateFactoriesAsync(model);
            return View(model);
        }

        try
        {
            var request = await _requestService.CreateRequestAsync(
                brand.Id,
                model.FactoryOrganizationId,
                model.ProductType,
                model.DesignSpecification,
                model.MaterialDescription,
                model.Quantity,
                model.InitialOfferPrice,
                notes: model.Notes,
                actorUserId: User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty);
            TempData["Notice"] = _L["Msg_ReqSent"];
            return RedirectToAction(nameof(Details), new { id = request.Id });
        }
        catch (QuotaExceededException ex)
        {
            ViewBag.QuotaExceeded = true;
            ModelState.AddModelError(string.Empty, _L["Sub_QuotaRequestReached", ex.MaxAllowed]);
            await PopulateFactoriesAsync(model);
            return View(model);
        }
        catch (InvalidOperationException)
        {
            ModelState.AddModelError(nameof(model.FactoryOrganizationId), _L["Msg_ChooseFactory"]);
            await PopulateFactoriesAsync(model);
            return View(model);
        }
    }

    [HttpGet]
    public async Task<IActionResult> Details(int id)
    {
        var organization = await GetCurrentOrganizationAsync();
        if (organization is null)
            return Forbid();

        var request = await _requestService.GetByIdAsync(id);
        if (request is null || (request.BrandOrganizationId != organization.Id && request.FactoryOrganizationId != organization.Id))
            return NotFound();

        return View(request);
    }

    [Authorize(Roles = "Factory")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CounterOffer(RequestDecisionViewModel model)
    {
        var factory = await GetCurrentOrganizationAsync(OrganizationType.Factory);
        if (factory is null)
            return Forbid();
        if (!ModelState.IsValid)
            return RedirectWithError(model.RequestId, _L["Msg_PositivePrice"]);

        var result = await _requestService.CounterOfferAsync(model.RequestId, factory.Id,
            User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty, model.Price, model.Note ?? string.Empty);
        return result ? RedirectWithNotice(model.RequestId, _L["Msg_CounterSent"])
            : RedirectWithError(model.RequestId, _L["Msg_NotAwaitingFactory"]);
    }

    [Authorize(Roles = "Brand")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ReviseOffer(RequestDecisionViewModel model)
    {
        var brand = await GetCurrentOrganizationAsync(OrganizationType.Brand);
        if (brand is null)
            return Forbid();
        if (!ModelState.IsValid)
            return RedirectWithError(model.RequestId, _L["Msg_PositivePrice"]);

        var result = await _requestService.ReviseOfferAsync(model.RequestId, brand.Id,
            User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty, model.Price, model.Note ?? string.Empty);
        return result ? RedirectWithNotice(model.RequestId, _L["Msg_RevisedSent"])
            : RedirectWithError(model.RequestId, _L["Msg_NotAwaitingBrand"]);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Accept(int id, string? note)
    {
        var organization = await GetCurrentOrganizationAsync();
        if (organization is null)
            return Forbid();
        var accepted = await _requestService.AcceptRequestAsync(id, organization.Id,
            User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty, note);
        return accepted ? RedirectWithNotice(id, _L["Msg_OfferAccepted"])
            : RedirectWithError(id, _L["Msg_OfferNoLongerAvailable"]);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Reject(int id, string? note)
    {
        var organization = await GetCurrentOrganizationAsync();
        if (organization is null)
            return Forbid();
        var rejected = await _requestService.RejectRequestAsync(id, organization.Id,
            User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty, note);
        return rejected ? RedirectWithNotice(id, _L["Msg_OfferDeclined"])
            : RedirectWithError(id, _L["Msg_DeclineNoLongerAvailable"]);
    }

    [Authorize(Roles = "Brand")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Cancel(int id)
    {
        var brand = await GetCurrentOrganizationAsync(OrganizationType.Brand);
        if (brand is null)
            return Forbid();
        var cancelled = await _requestService.CancelRequestAsync(id, brand.Id,
            User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty);
        return cancelled ? RedirectWithNotice(id, _L["Msg_ReqCancelled"])
            : RedirectWithError(id, _L["Msg_OnlyOpenCancel"]);
    }

    private async Task<Organization?> GetCurrentOrganizationAsync(OrganizationType? type = null)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (userId is null)
            return null;
        var query = _context.Organizations.AsNoTracking().Where(item => item.OwnerUserId == userId);
        if (type is not null)
            query = query.Where(item => item.Type == type.Value);
        return await query.SingleOrDefaultAsync();
    }

    private async Task PopulateFactoriesAsync(CreateManufacturingRequestViewModel model)
    {
        model.Factories = await _context.Organizations.AsNoTracking()
            .Where(item => item.Type == OrganizationType.Factory && item.VerificationStatus == VerificationStatus.Verified)
            .OrderBy(item => item.Name)
            .Select(item => new SelectListItem(item.Name + " · " + item.City, item.Id.ToString()))
            .ToListAsync();
    }

    private IActionResult RedirectWithNotice(int id, string message)
    {
        TempData["Notice"] = message;
        return RedirectToAction(nameof(Details), new { id });
    }

    private IActionResult RedirectWithError(int id, string message)
    {
        TempData["Error"] = message;
        return RedirectToAction(nameof(Details), new { id });
    }
}
