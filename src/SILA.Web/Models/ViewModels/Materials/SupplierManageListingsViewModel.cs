using SILA.Web.Models.Entities;

namespace SILA.Web.Models.ViewModels.Materials;

public class SupplierManageListingsViewModel
{
    public IEnumerable<MaterialListing> Listings { get; set; } = new List<MaterialListing>();

    public Organization? SupplierOrganization { get; set; }

    public bool IsVerified { get; set; }

    public int TotalCount => Listings.Count();

    public int ActiveCount => Listings.Count(l => l.IsActive);

    public int OutOfStockCount => Listings.Count(l => l.IsActive && l.AvailableQuantity == 0);
}

