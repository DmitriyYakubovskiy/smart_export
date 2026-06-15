namespace smart_export.Models.Responses;

public class DatasetExportJobResponse
{
    public long Id { get; set; }

    public string Format { get; set; } = string.Empty;

    public string Status { get; set; } = string.Empty;

    public int Progress { get; set; }

    public string? Message { get; set; }

    public DateTime RequestedAtUtc { get; set; }

    public DateTime? StartedAtUtc { get; set; }

    public DateTime? CompletedAtUtc { get; set; }

    public string? FileName { get; set; }

    public long? FileSizeBytes { get; set; }
}
