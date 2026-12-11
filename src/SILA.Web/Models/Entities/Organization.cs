using SILA.Web.Models.Enums;

namespace SILA.Web.Models.Entities;

public class Organization
{
    public int Id { get; set; }

    public string OwnerUserId { get; set; } = string.Empty;
    public ApplicationUser OwnerUser { get; set; } = null!;

    public OrganizationType Type { get; set; }

    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string City { get; set; } = string.Empty;
    public string ContactPhone { get; set; } = string.Empty;
    public string? LogoPath { get; set; }

    // Brand-specific fields
    public string? InstagramUrl { get; set; }
    public string? PortfolioText { get; set; }

    // Factory-specific fields
    public string? Address { get; set; }

    // Verification
    public VerificationStatus VerificationStatus { get; set; } = VerificationStatus.Unverified;
    public string? VerificationNote { get; set; }

    // Subscription
    public SubscriptionPlan SubscriptionPlan { get; set; } = SubscriptionPlan.Free;
    public DateTime? SubscriptionExpiresAt { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }

    // Navigation collections
    public ICollection<VerificationDocument> VerificationDocuments { get; set; } = new List<VerificationDocument>();
    public ICollection<MaterialListing> MaterialListings { get; set; } = new List<MaterialListing>();
    public ICollection<MaterialOrder> BuyerOrders { get; set; } = new List<MaterialOrder>();
    public ICollection<MaterialOrder> SupplierOrders { get; set; } = new List<MaterialOrder>();
    public ICollection<ManufacturingRequest> BrandRequests { get; set; } = new List<ManufacturingRequest>();
    public ICollection<ManufacturingRequest> FactoryRequests { get; set; } = new List<ManufacturingRequest>();
    public ICollection<SubscriptionUpgradeRequest> SubscriptionUpgradeRequests { get; set; } = new List<SubscriptionUpgradeRequest>();
}
