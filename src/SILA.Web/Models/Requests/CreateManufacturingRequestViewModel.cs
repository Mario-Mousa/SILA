using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace SILA.Web.Models.Requests;

public class CreateManufacturingRequestViewModel
{
    [Range(1, int.MaxValue)]
    [Display(Name = "Factory")]
    public int FactoryOrganizationId { get; set; }

    [Required, StringLength(100)]
    [Display(Name = "Product type")]
    public string ProductType { get; set; } = string.Empty;

    [Required, StringLength(2000, MinimumLength = 10)]
    [Display(Name = "Design and production specifications")]
    public string DesignSpecification { get; set; } = string.Empty;

    [Required, StringLength(2000, MinimumLength = 3)]
    [Display(Name = "Materials and fabric")]
    public string MaterialDescription { get; set; } = string.Empty;

    [Range(1, 1000000)]
    public int Quantity { get; set; }

    [Range(typeof(decimal), "0.01", "9999999999999999.99", ParseLimitsInInvariantCulture = true)]
    [Display(Name = "Target price per unit (EGP)")]
    public decimal InitialOfferPrice { get; set; }

    [StringLength(1000)]
    public string? Notes { get; set; }

    public IReadOnlyList<SelectListItem> Factories { get; set; } = [];
}
