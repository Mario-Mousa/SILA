using System.ComponentModel.DataAnnotations;

namespace SILA.Web.Models.ViewModels.Account;

public class ResendConfirmationEmailViewModel
{
    [Required(ErrorMessage = "Email address is required.")]
    [EmailAddress(ErrorMessage = "Please enter a valid email address.")]
    [Display(Name = "Registered Email Address")]
    public string Email { get; set; } = string.Empty;
}

