using SILA.Web.Models.Enums;

namespace SILA.Web.Models.Entities;

public class SubscriptionUpgradeRequest
{
    public int Id { get; set; }

    public int OrganizationId { get; set; }
    public Organization Organization { get; set; } = null!;

    public SubscriptionPlan RequestedPlan { get; set; }
    public SubscriptionUpgradeStatus Status { get; set; } = SubscriptionUpgradeStatus.Pending;

    public string PaymentReference { get; set; } = string.Empty;
    public string? Note { get; set; }
    public string? AdminNote { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? ReviewedAt { get; set; }
}
