using SILA.Web.Models.Enums;

namespace SILA.Web.Models.Entities;

public class MaterialOrder
{
    public int Id { get; set; }

    public int BuyerOrganizationId { get; set; }
    public Organization BuyerOrganization { get; set; } = null!;

    public int SupplierOrganizationId { get; set; }
    public Organization SupplierOrganization { get; set; } = null!;

    public MaterialOrderStatus Status { get; set; } = MaterialOrderStatus.PendingReview;

    public decimal TotalAmount { get; set; }
    public string? RejectionReason { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }

    public ICollection<MaterialOrderLine> Lines { get; set; } = new List<MaterialOrderLine>();
    public ICollection<StockMovement> StockMovements { get; set; } = new List<StockMovement>();
}
