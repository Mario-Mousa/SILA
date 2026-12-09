namespace SILA.Web.Models.Entities;

public class MaterialOrderLine
{
    public int Id { get; set; }

    public int MaterialOrderId { get; set; }
    public MaterialOrder MaterialOrder { get; set; } = null!;

    public int MaterialListingId { get; set; }
    public MaterialListing MaterialListing { get; set; } = null!;

    public string MaterialNameSnapshot { get; set; } = string.Empty;
    public string UnitSnapshot { get; set; } = string.Empty;
    public decimal UnitPriceSnapshot { get; set; }

    public int Quantity { get; set; }
    public decimal LineTotal { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
