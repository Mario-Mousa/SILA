using System.ComponentModel.DataAnnotations;

namespace SILA.Web.Models.Materials;

public class MaterialListingInputModel
{
    public int Id { get; set; }

    [Required, StringLength(150)]
    public string Name { get; set; } = string.Empty;

    [Required, StringLength(100)]
    public string Category { get; set; } = string.Empty;

    [StringLength(2000)]
    public string? Description { get; set; }

    [Required, StringLength(30)]
    public string Unit { get; set; } = string.Empty;

    [Range(typeof(decimal), "0.01", "9999999999999999", ParseLimitsInInvariantCulture = true)]
    [Display(Name = "Price (EGP)")]
    public decimal UnitPrice { get; set; }

    [Range(0, int.MaxValue)]
    [Display(Name = "Available quantity")]
    public int AvailableQuantity { get; set; }
}
