using System.ComponentModel.DataAnnotations;

namespace SILA.Web.Models.ViewModels.ManufacturingRequests;

public sealed class RequestDecisionViewModel
{
    [Range(1, int.MaxValue)]
    public int RequestId { get; set; }

    [StringLength(500)]
    public string? Note { get; set; }
}
