using SILA.Web.Models.Entities;

namespace SILA.Web.Models.ViewModels.Materials;

public class MaterialCatalogViewModel
{
    public IEnumerable<MaterialListing> Listings { get; set; } = new List<MaterialListing>();

    public string? SearchTerm { get; set; }

    public string? SelectedCategory { get; set; }

    public IEnumerable<string> Categories { get; set; } = new List<string>();

    public int CurrentPage { get; set; } = 1;

    public int TotalPages { get; set; } = 1;

    public int TotalCount { get; set; } = 0;

    public int PageSize { get; set; } = 12;
}

