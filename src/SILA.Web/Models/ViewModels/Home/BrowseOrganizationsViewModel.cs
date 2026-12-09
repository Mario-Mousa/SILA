using SILA.Web.Models.Entities;
using SILA.Web.Models.Enums;

namespace SILA.Web.Models.ViewModels.Home;

public class BrowseOrganizationsViewModel
{
    public OrganizationType OrganizationType { get; set; }

    public IEnumerable<Organization> Organizations { get; set; } = new List<Organization>();

    public string? SearchTerm { get; set; }

    public string? SelectedCity { get; set; }

    public IEnumerable<string> AvailableCities { get; set; } = new List<string>();

    public int CurrentPage { get; set; } = 1;

    public int TotalPages { get; set; } = 1;

    public int TotalCount { get; set; } = 0;

    public int PageSize { get; set; } = 9;
}

