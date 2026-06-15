namespace smart_export.Entities;

public class DatasetColumnDefinition
{
    public int Id { get; set; }

    public string FieldKey { get; set; } = string.Empty;

    public string FieldLabel { get; set; } = string.Empty;

    public ICollection<DatasetColumn> DatasetColumns { get; set; } = new List<DatasetColumn>();
}
