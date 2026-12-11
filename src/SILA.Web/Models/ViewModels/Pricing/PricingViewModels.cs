using System.ComponentModel.DataAnnotations;
using SILA.Web.Models.Enums;
using SILA.Web.Services.Interfaces;

namespace SILA.Web.Models.ViewModels.Pricing;

public sealed class PricingPageViewModel
{
    public IReadOnlyList<SubscriptionPlanDefinition> Plans { get; set; } = [];
    public OrganizationQuotaSummary? Quota { get; set; }
    public string? OrganizationName { get; set; }
    public bool IsAuthenticated { get; set; }
    public bool IsAdmin { get; set; }
    public UpgradeRequestInputModel UpgradeForm { get; set; } = new();
}

public sealed class UpgradeRequestInputModel
{
    [Required]
    public SubscriptionPlan RequestedPlan { get; set; } = SubscriptionPlan.Pro;

    [Required(ErrorMessage = "Transfer reference is required.")]
    [StringLength(100)]
    public string PaymentReference { get; set; } = string.Empty;

    [StringLength(500)]
    public string? Note { get; set; }
}
