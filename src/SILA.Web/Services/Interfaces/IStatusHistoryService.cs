using SILA.Web.Models.Entities;
using SILA.Web.Models.Enums;

namespace SILA.Web.Services.Interfaces;

/// <summary>
/// Service contract for recording and querying immutable audit trails of status transitions.
/// </summary>
public interface IStatusHistoryService
{
    /// <summary>
    /// Appends a new immutable status transition audit record.
    /// </summary>
    Task LogHistoryAsync(
        StatusRecordType recordType,
        int recordId,
        string fromStatus,
        string toStatus,
        string changedByUserId,
        string? note = null);

    /// <summary>
    /// Retrieves full chronologically-ordered status history for a specific request or order.
    /// </summary>
    Task<IEnumerable<StatusHistory>> GetHistoryAsync(StatusRecordType recordType, int recordId);
}

