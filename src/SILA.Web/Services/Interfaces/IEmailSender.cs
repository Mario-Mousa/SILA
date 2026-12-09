namespace SILA.Web.Services.Interfaces;

/// <summary>
/// Service contract for sending verification emails.
/// </summary>
public interface IEmailSender
{
    /// <summary>
    /// Sends an email message asynchronously.
    /// </summary>
    Task SendEmailAsync(string email, string subject, string htmlMessage);
}

