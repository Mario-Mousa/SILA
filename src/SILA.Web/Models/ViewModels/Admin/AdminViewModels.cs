using System.ComponentModel.DataAnnotations;
using SILA.Web.Models.Entities;
using SILA.Web.Models.Enums;

namespace SILA.Web.Models.ViewModels.Admin;

public class AdminPendingListViewModel
{
    public IEnumerable<Organization> PendingOrganizations { get; set; } = new List<Organization>();
    public int TotalPendingCount { get; set; }
    public IReadOnlyList<SubscriptionUpgradeRequest> PendingUpgrades { get; set; } = [];
    public int TotalPendingUpgradesCount { get; set; }
    public string ActiveTab { get; set; } = "verifications";
}

public class AdminReviewViewModel
{
    public Organization Organization { get; set; } = null!;
    public IEnumerable<VerificationDocument> Documents { get; set; } = new List<VerificationDocument>();
    public AdminDecisionInputModel Decision { get; set; } = new();
}

public class AdminDecisionInputModel
{
    public int OrganizationId { get; set; }

    [Required(ErrorMessage = "Action decision is required.")]
    public string Action { get; set; } = string.Empty; // "Approve" or "Reject"

    [StringLength(500, ErrorMessage = "Note cannot exceed 500 characters.")]
    [Display(Name = "Feedback Note (Mandatory if rejected)")]
    public string? Note { get; set; }
}

