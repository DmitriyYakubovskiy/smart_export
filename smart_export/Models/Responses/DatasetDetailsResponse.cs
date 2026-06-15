namespace smart_export.Models.Responses;

public class DatasetDetailsResponse
{
    public long Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; }

    public string? CreatedByEmail { get; set; }

    public int ItemCount { get; set; }

    public string GenerationStatus { get; set; } = "Pending";

    public int GenerationProgress { get; set; }

    public string? GenerationMessage { get; set; }

    public DateTime? GenerationStartedAtUtc { get; set; }

    public DateTime? GenerationCompletedAtUtc { get; set; }

    public bool SourceCsvAvailable { get; set; }

    public long? SourceCsvSizeBytes { get; set; }

    public List<DatasetColumnResponse> Columns { get; set; } = [];

    public List<DatasetAppliedFilterResponse> AppliedFilters { get; set; } = [];

    public List<long> AnamnesisIds { get; set; } = [];

    public List<DatasetExportJobResponse> ExportJobs { get; set; } = [];
}
