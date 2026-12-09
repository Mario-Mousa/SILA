using SILA.Web.Models.Enums;

namespace SILA.Web.Models.Entities;

public class StatusHistory
{
    public int Id { get; set; }

    public StatusRecordType RecordType { get; set; }
    public int RecordId { get; set; }

    public string FromStatus { get; set; } = string.Empty;
    public string ToStatus { get; set; } = string.Empty;

    public string ChangedByUserId { get; set; } = string.Empty;
    public ApplicationUser? ChangedByUser { get; set; }

    public string? Note { get; set; }

    public DateTime ChangedAt { get; set; } = DateTime.UtcNow;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
