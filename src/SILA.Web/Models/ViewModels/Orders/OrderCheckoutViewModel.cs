using System.ComponentModel.DataAnnotations;

namespace SILA.Web.Models.ViewModels.Orders;

public class OrderCheckoutViewModel
{
    public int ListingId { get; set; }
    public string ListingName { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public string Unit { get; set; } = string.Empty;
    public decimal UnitPrice { get; set; }
    public int AvailableQuantity { get; set; }

    [Required(ErrorMessage = "Quantity is required.")]
    [Range(1, int.MaxValue, ErrorMessage = "Quantity must be at least 1 unit.")]
    public int Quantity { get; set; } = 1;

    public int SupplierOrgId { get; set; }
    public string SupplierName { get; set; } = string.Empty;
    public string SupplierCity { get; set; } = string.Empty;
    public string SupplierPhone { get; set; } = string.Empty;

    public decimal EstimatedTotal => Quantity * UnitPrice;
    public bool IsOutOfStock => AvailableQuantity <= 0;
}

public class OrderCheckoutSubmitModel
{
    [Required]
    public int ListingId { get; set; }

    [Required]
    public int SupplierOrgId { get; set; }

    [Required(ErrorMessage = "Quantity is required.")]
    [Range(1, int.MaxValue, ErrorMessage = "Quantity must be a positive integer.")]
    public int Quantity { get; set; }
}
