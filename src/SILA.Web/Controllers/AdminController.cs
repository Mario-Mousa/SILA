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
    private readonly ISubscriptionService? _subscriptionService;
    private readonly ILogger<AdminController> _logger;
    private readonly IAppLocalizer _L;

    public AdminController(
        IOrganizationService organizationService,
        IVerificationService verificationService,
        ILogger<AdminController> logger,
        ISubscriptionService? subscriptionService = null,
        IAppLocalizer? localizer = null)
    {
        _organizationService = organizationService;
        _verificationService = verificationService;
        _logger = logger;
        _subscriptionService = subscriptionService;
        _L = localizer ?? NullAppLocalizer.Instance;
    }

    [HttpGet]
    public async Task<IActionResult> Index(string tab = "verifications")
    {
        var pendingOrgs = (await _verificationService.GetPendingOrganizationsAsync()).ToList();
        var pendingUpgrades = _subscriptionService is not null
            ? await _subscriptionService.GetPendingUpgradeRequestsAsync()
            : [];

        var activeTab = string.Equals(tab, "upgrades", StringComparison.OrdinalIgnoreCase)
            ? "upgrades"
            : "verifications";

        var model = new AdminPendingListViewModel
        {
            PendingOrganizations = pendingOrgs,
            TotalPendingCount = pendingOrgs.Count,
            PendingUpgrades = pendingUpgrades,
            TotalPendingUpgradesCount = pendingUpgrades.Count,
            ActiveTab = activeTab
        };

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ApproveUpgrade(int requestId, string? adminNote)
    {
        if (_subscriptionService is null || requestId <= 0)
            return BadRequest();

        var approved = await _subscriptionService.ApproveUpgradeRequestAsync(requestId, adminNote);
        TempData[approved ? "SuccessMessage" : "ErrorMessage"] = approved
            ? _L["Admin_UpgradeApprovedMsg", requestId]
            : _L["Admin_UpgradeActionFail"];

        return RedirectToAction(nameof(Index), new { tab = "upgrades" });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> RejectUpgrade(int requestId, string? adminNote)
    {
        if (_subscriptionService is null || requestId <= 0)
            return BadRequest();

        if (string.IsNullOrWhiteSpace(adminNote))
        {
            TempData["ErrorMessage"] = _L["Admin_UpgradeRejectNoteReq"];
            return RedirectToAction(nameof(Index), new { tab = "upgrades" });
        }

        var rejected = await _subscriptionService.RejectUpgradeRequestAsync(requestId, adminNote);
        TempData[rejected ? "SuccessMessage" : "ErrorMessage"] = rejected
            ? _L["Admin_UpgradeRejectedMsg", requestId]
            : _L["Admin_UpgradeActionFail"];

        return RedirectToAction(nameof(Index), new { tab = "upgrades" });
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

