using System.ComponentModel.DataAnnotations;

namespace SILA.Web.Models.Requests;

public class RequestDecisionViewModel
{
    [Required]
    public int RequestId { get; set; }

    [Range(typeof(decimal), "0.01", "9999999999999999.99", ParseLimitsInInvariantCulture = true)]
    [Display(Name = "Price per unit (EGP)")]
    public decimal Price { get; set; }

    [StringLength(500)]
    public string? Note { get; set; }
}
