using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using SILA.Web.Models.Entities;
using SILA.Web.Models.ViewModels.Pricing;
using SILA.Web.Services.Interfaces;
using SILA.Web.Services.Localization;

namespace SILA.Web.Controllers;

public sealed class PricingController : Controller
{
    private readonly ISubscriptionService _subscriptionService;
    private readonly IOrganizationService _organizationService;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IAppLocalizer _L;

    public PricingController(
        ISubscriptionService subscriptionService,
        IOrganizationService organizationService,
        UserManager<ApplicationUser> userManager,
        IAppLocalizer? localizer = null)
    {
        _subscriptionService = subscriptionService;
        _organizationService = organizationService;
        _userManager = userManager;
        _L = localizer ?? NullAppLocalizer.Instance;
    }

    [HttpGet]
    [AllowAnonymous]
    public async Task<IActionResult> Index()
    {
        var model = new PricingPageViewModel
        {
            Plans = _subscriptionService.GetPlans(),
            IsAuthenticated = User.Identity?.IsAuthenticated == true,
            IsAdmin = User.IsInRole("Admin")
        };

        if (model.IsAuthenticated && !model.IsAdmin)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user is not null)
            {
                var org = await _organizationService.GetByUserIdAsync(user.Id);
                if (org is not null)
                {
                    model.OrganizationName = org.Name;
                    model.Quota = await _subscriptionService.GetOrganizationQuotaAsync(org.Id);
                }
            }
        }

        return View(model);
    }

    [HttpPost]
    [Authorize(Roles = "Brand,Factory,Supplier")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> RequestUpgrade(UpgradeRequestInputModel input)
    {
        var user = await _userManager.GetUserAsync(User);
        if (user is null)
            return Challenge();

        var org = await _organizationService.GetByUserIdAsync(user.Id);
        if (org is null)
            return Forbid();

        if (!ModelState.IsValid)
        {
            TempData["ErrorMessage"] = _L["Sub_UpgradeError", _L["Sub_RefLabel"]];
            return RedirectToAction(nameof(Index));
        }

        try
        {
            await _subscriptionService.SubmitUpgradeRequestAsync(
                org.Id,
                input.RequestedPlan,
                input.PaymentReference,
                input.Note);

            TempData["SuccessMessage"] = _L["Sub_UpgradeSubmitted", input.RequestedPlan.ToString()];
        }
        catch (Exception ex) when (ex is ArgumentException or InvalidOperationException)
        {
            TempData["ErrorMessage"] = _L["Sub_UpgradeError", ex.Message];
        }

        return RedirectToAction(nameof(Index));
    }
}
