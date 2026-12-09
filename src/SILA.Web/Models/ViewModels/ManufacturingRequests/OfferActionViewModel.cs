using System.ComponentModel.DataAnnotations;

namespace SILA.Web.Models.ViewModels.ManufacturingRequests;

public sealed class OfferActionViewModel
{
    [Range(1, int.MaxValue)]
    public int RequestId { get; set; }

    [Range(typeof(decimal), "0.01", "9999999999999999", ParseLimitsInInvariantCulture = true, ErrorMessage = "Offer price per unit must be greater than zero.")]
    [Display(Name = "Offer price per unit (EGP)")]
    public decimal OfferPrice { get; set; }

    [Required, StringLength(500)]
    [Display(Name = "Note to the other party")]
    public string Note { get; set; } = string.Empty;
}
