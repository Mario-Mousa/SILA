using System.ComponentModel.DataAnnotations;

namespace SILA.Web.Models.Entities;

public class MaterialListing
{
    public int Id { get; set; }

    public int SupplierOrganizationId { get; set; }
    public Organization SupplierOrganization { get; set; } = null!;

    public string Name { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string Unit { get; set; } = string.Empty;

    public decimal UnitPrice { get; set; }
    public int AvailableQuantity { get; set; }
    public bool IsActive { get; set; } = true;

    [Timestamp]
    public byte[] RowVersion { get; set; } = [];

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }

    public ICollection<MaterialOrderLine> OrderLines { get; set; } = new List<MaterialOrderLine>();
    public ICollection<StockMovement> StockMovements { get; set; } = new List<StockMovement>();
}
