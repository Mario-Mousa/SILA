using Microsoft.AspNetCore.Identity;

namespace SILA.Web.Models.Entities;

public class ApplicationUser : IdentityUser
{
    public string FullName { get; set; } = string.Empty;

    public Organization? Organization { get; set; }

    public ICollection<Notification> Notifications { get; set; } = new List<Notification>();
}
