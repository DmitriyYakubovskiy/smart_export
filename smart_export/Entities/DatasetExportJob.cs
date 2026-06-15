namespace smart_export.Entities;

public class DatasetExportJob
{
    public long Id { get; set; }

    public long DatasetId { get; set; }

    public Dataset? Dataset { get; set; }

    public DatasetExportFormat Format { get; set; }

    public DatasetJobStatus Status { get; set; } = DatasetJobStatus.Pending;

    public int Progress { get; set; }

    public string? Message { get; set; }

    public string RequestedByUserId { get; set; } = string.Empty;

    public ApplicationUser? RequestedByUser { get; set; }

    public DateTime RequestedAtUtc { get; set; }

    public DateTime? StartedAtUtc { get; set; }

    public DateTime? CompletedAtUtc { get; set; }

    public string? FilePath { get; set; }

    public string? FileName { get; set; }

    public long? FileSizeBytes { get; set; }
}
