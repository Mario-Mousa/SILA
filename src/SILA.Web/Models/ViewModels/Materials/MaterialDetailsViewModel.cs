using SILA.Web.Models.Entities;

namespace SILA.Web.Models.ViewModels.Materials;

public class MaterialDetailsViewModel
{
    public MaterialListing Listing { get; set; } = null!;

    public bool CanOrder { get; set; }

    public bool IsOwnerSupplier { get; set; }

    public bool IsOutOfStock => Listing.AvailableQuantity <= 0;
}

