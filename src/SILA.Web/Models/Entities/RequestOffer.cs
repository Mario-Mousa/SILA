namespace SILA.Web.Models.Entities;

public class RequestOffer
{
    public int Id { get; set; }

    public int ManufacturingRequestId { get; set; }
    public ManufacturingRequest ManufacturingRequest { get; set; } = null!;

    public int OfferedByOrganizationId { get; set; }
    public Organization OfferedByOrganization { get; set; } = null!;

    public decimal UnitPrice { get; set; }
    public string? Note { get; set; }
    public int RoundNumber { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
