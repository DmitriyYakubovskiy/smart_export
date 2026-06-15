namespace smart_export.Models.Responses;

public class DatasetHistoryItemResponse
{
    public long Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; }

    public string? CreatedByEmail { get; set; }

    public int ItemCount { get; set; }

    public int FieldCount { get; set; }

    public string GenerationStatus { get; set; } = "Pending";

    public int GenerationProgress { get; set; }

    public string? GenerationMessage { get; set; }

    public bool SourceCsvAvailable { get; set; }
}
