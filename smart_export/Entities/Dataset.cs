namespace smart_export.Entities;

public class Dataset
{
    public long Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; }

    public string CreatedByUserId { get; set; } = string.Empty;

    public ApplicationUser? CreatedByUser { get; set; }

    public int ItemCount { get; set; }

    public string FilterSnapshotJson { get; set; } = "{}";

    public DatasetJobStatus GenerationStatus { get; set; } = DatasetJobStatus.Pending;

    public int GenerationProgress { get; set; }

    public string? GenerationMessage { get; set; }

    public DateTime? GenerationStartedAtUtc { get; set; }

    public DateTime? GenerationCompletedAtUtc { get; set; }

    public string? SourceCsvPath { get; set; }

    public long? SourceCsvSizeBytes { get; set; }

    public ICollection<DatasetColumn> Columns { get; set; } = new List<DatasetColumn>();

    public ICollection<DatasetAnamnesis> Anamneses { get; set; } = new List<DatasetAnamnesis>();

    public ICollection<DatasetExportJob> ExportJobs { get; set; } = new List<DatasetExportJob>();
}
