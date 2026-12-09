namespace SILA.Web.Models.Entities;

public class StockMovement
{
    public int Id { get; set; }

    public int MaterialListingId { get; set; }
    public MaterialListing MaterialListing { get; set; } = null!;

    public int MaterialOrderId { get; set; }
    public MaterialOrder MaterialOrder { get; set; } = null!;

    public int QuantityChange { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
