using SILA.Web.Models.Entities;

namespace SILA.Web.Services.Interfaces;

/// <summary>
/// Service contract for managing in-app notifications and unread alert counts.
/// </summary>
public interface INotificationService
{
    /// <summary>
    /// Creates a new in-app notification for a designated user.
    /// </summary>
    Task<Notification> CreateNotificationAsync(string recipientUserId, string message, string? linkUrl = null);

    /// <summary>
    /// Retrieves a paginated list of notifications for a given user.
    /// </summary>
    Task<IEnumerable<Notification>> GetUserNotificationsAsync(string recipientUserId, bool unreadOnly = false, int page = 1, int pageSize = 20);

    /// <summary>
    /// Gets the count of unread notifications for a user to display on the top nav bell icon.
    /// </summary>
    Task<int> GetUnreadCountAsync(string recipientUserId);

    /// <summary>
    /// Marks a specific notification as read.
    /// </summary>
    Task<bool> MarkAsReadAsync(int notificationId, string recipientUserId);

    /// <summary>
    /// Marks all unread notifications for a user as read.
    /// </summary>
    Task<bool> MarkAllAsReadAsync(string recipientUserId);
}

