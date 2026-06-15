namespace smart_export.Entities;

public class DatasetColumn
{
    public long Id { get; set; }

    public long DatasetId { get; set; }

    public Dataset? Dataset { get; set; }

    public int ColumnDefinitionId { get; set; }

    public DatasetColumnDefinition? ColumnDefinition { get; set; }

    public int SortOrder { get; set; }
}
