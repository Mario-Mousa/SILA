namespace SILA.Web.Models.ViewModels.ManufacturingRequests;

public sealed class OfferTimelineViewModel
{
    public int RoundNumber { get; init; }
    public string ActorName { get; init; } = string.Empty;
    public decimal UnitPrice { get; init; }
    public string? Note { get; init; }
    public DateTime CreatedAt { get; init; }
}
