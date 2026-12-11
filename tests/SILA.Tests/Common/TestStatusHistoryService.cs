using SILA.Web.Data;
using SILA.Web.Models.Entities;
using SILA.Web.Models.Enums;
using SILA.Web.Services.Implementations;
using SILA.Web.Services.Interfaces;

namespace SILA.Tests.Common;

public class TestStatusHistoryService : IStatusHistoryService
{
    private readonly StatusHistoryService _inner;

    public TestStatusHistoryService(ApplicationDbContext context)
    {
        _inner = new StatusHistoryService(context);
    }

    public Task LogHistoryAsync(
        StatusRecordType recordType,
        int recordId,
        string fromStatus,
        string toStatus,
        string changedByUserId,
        string? note = null)
    {
        var normalizedFrom = string.IsNullOrWhiteSpace(fromStatus) ? "New" : fromStatus;
        return _inner.LogHistoryAsync(recordType, recordId, normalizedFrom, toStatus, changedByUserId, note);
    }

    public Task<IEnumerable<StatusHistory>> GetHistoryAsync(StatusRecordType recordType, int recordId)
    {
        return _inner.GetHistoryAsync(recordType, recordId);
    }
}
