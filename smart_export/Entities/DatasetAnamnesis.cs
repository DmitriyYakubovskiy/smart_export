namespace smart_export.Entities;

public class DatasetAnamnesis
{
    public long Id { get; set; }

    public long DatasetId { get; set; }

    public Dataset? Dataset { get; set; }

    public long StructuredAnamnesisId { get; set; }

    public StructuredAnamnesis? StructuredAnamnesis { get; set; }

    public int SortOrder { get; set; }
}
