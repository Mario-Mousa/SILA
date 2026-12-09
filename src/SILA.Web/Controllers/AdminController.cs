using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SILA.Web.Models.ViewModels.Admin;
using SILA.Web.Services.Interfaces;
using SILA.Web.Services.Localization;

namespace SILA.Web.Controllers;

[Authorize(Roles = "Admin")]
public class AdminController : Controller
{
    private readonly IOrganizationService _organizationService;
    private readonly IVerificationService _verificationService;
    private readonly ILogger<AdminController> _logger;
    private readonly IAppLocalizer _L;

    public AdminController(
        IOrganizationService organizationService,
        IVerificationService verificationService,
        ILogger<AdminController> logger,
        IAppLocalizer? localizer = null)
    {
        _organizationService = organizationService;
        _verificationService = verificationService;
        _logger = logger;
        _L = localizer ?? NullAppLocalizer.Instance;
    }

    // ─────────────────────────────────────────────────────────────
    // 1. PENDING VERIFICATIONS QUEUE
    // ─────────────────────────────────────────────────────────────

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var pendingOrgs = (await _verificationService.GetPendingOrganizationsAsync()).ToList();

        var model = new AdminPendingListViewModel
        {
            PendingOrganizations = pendingOrgs,
            TotalPendingCount = pendingOrgs.Count
        };

        return View(model);
    }

    // ─────────────────────────────────────────────────────────────
    // 2. REVIEW ORGANIZATION DETAILS & DOCUMENTS
    // ─────────────────────────────────────────────────────────────

    [HttpGet]
    public async Task<IActionResult> Review(int id)
    {
        var org = await _organizationService.GetByIdAsync(id);
        if (org == null)
        {
            return NotFound("Organization not found.");
        }

        var documents = await _verificationService.GetDocumentsByOrganizationIdAsync(id);

        var model = new AdminReviewViewModel
        {
            Organization = org,
            Documents = documents,
            Decision = new AdminDecisionInputModel
            {
                OrganizationId = org.Id
            }
        };

        return View(model);
    }

    // ─────────────────────────────────────────────────────────────
    // 3. APPROVE / REJECT DECISION
    // ─────────────────────────────────────────────────────────────

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Decide(AdminDecisionInputModel model)
    {
        if (model.OrganizationId <= 0)
        {
            return BadRequest("Invalid organization ID.");
        }

        var org = await _organizationService.GetByIdAsync(model.OrganizationId);
        if (org == null)
        {
            return NotFound(_L["Msg_OrgNotFound"]);
        }

        if (string.Equals(model.Action, "Approve", StringComparison.OrdinalIgnoreCase))
        {
            await _verificationService.ApproveOrganizationAsync(model.OrganizationId, model.Note);
            TempData["SuccessMessage"] = _L["Msg_AdminApproved", org.Name];
            return RedirectToAction(nameof(Index));
        }

        if (string.Equals(model.Action, "Reject", StringComparison.OrdinalIgnoreCase))
        {
            if (string.IsNullOrWhiteSpace(model.Note))
            {
                ModelState.AddModelError("Decision.Note", _L["Msg_AdminNoteRequired"]);

                var documents = await _verificationService.GetDocumentsByOrganizationIdAsync(model.OrganizationId);
                var reviewModel = new AdminReviewViewModel
                {
                    Organization = org,
                    Documents = documents,
                    Decision = model
                };

                return View(nameof(Review), reviewModel);
            }

            await _verificationService.RejectOrganizationAsync(model.OrganizationId, model.Note);
            TempData["SuccessMessage"] = _L["Msg_AdminRejected", org.Name];
            return RedirectToAction(nameof(Index));
        }

        return BadRequest(_L["Msg_UnknownAction"]);
    }
}

