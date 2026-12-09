using SILA.Web.Models.Enums;

namespace SILA.Web.Models.ViewModels.Home;

public class RoleChoiceViewModel
{
    public OrganizationType? SelectedRole { get; set; }

    public string ActionType { get; set; } = "Register"; // "Register" or "Login"
}

