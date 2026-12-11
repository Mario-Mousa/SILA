using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SILA.Web.Models.Api;
using SILA.Web.Services.Interfaces;

namespace SILA.Web.Controllers.Api;

[ApiController]
[AllowAnonymous]
[Route("api/plans")]
[Produces("application/json")]
public sealed class PlansApiController : ControllerBase
{
    private readonly ISubscriptionService _subscriptionService;

    public PlansApiController(ISubscriptionService subscriptionService)
    {
        _subscriptionService = subscriptionService;
    }

    /// <summary>
    /// Returns all available SILA business subscription plans, monthly prices in EGP, and feature quotas.
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<SubscriptionPlanDto>), StatusCodes.Status200OK)]
    public ActionResult<IReadOnlyList<SubscriptionPlanDto>> GetAll()
    {
        var plans = _subscriptionService.GetPlans()
            .Select(p => new SubscriptionPlanDto(
                Plan: p.Code,
                MonthlyPriceEgp: p.MonthlyPriceEgp,
                Currency: "EGP",
                MaxActiveListings: p.MaxActiveListings,
                MaxOpenManufacturingRequests: p.MaxOpenManufacturingRequests,
                SearchPriorityRank: p.SearchPriorityRank,
                HasProBadge: p.HasProBadge))
            .ToList();

        return Ok(plans);
    }
}
