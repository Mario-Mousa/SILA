using SILA.Web.Models.Enums;

namespace SILA.Web.Models.Entities;

public class ManufacturingRequest
{
    public int Id { get; set; }

    public int BrandOrganizationId { get; set; }
    public Organization BrandOrganization { get; set; } = null!;

    public int FactoryOrganizationId { get; set; }
    public Organization FactoryOrganization { get; set; } = null!;

    public string ProductType { get; set; } = string.Empty;
    public string DesignSpecification { get; set; } = string.Empty;
    public string MaterialDescription { get; set; } = string.Empty;
    public int Quantity { get; set; }

    public decimal CurrentOfferPrice { get; set; }
    public string? AttachmentPath { get; set; }
    public string? Notes { get; set; }

    public ManufacturingRequestStatus Status { get; set; } = ManufacturingRequestStatus.PendingApproval;
    public string? DecisionNote { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }

    public ICollection<RequestOffer> Offers { get; set; } = new List<RequestOffer>();
}
