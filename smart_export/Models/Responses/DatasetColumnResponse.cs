namespace smart_export.Models.Responses;

public class DatasetColumnResponse
{
    public int Id { get; set; }

    public string FieldKey { get; set; } = string.Empty;

    public string FieldLabel { get; set; } = string.Empty;

    public int SortOrder { get; set; }
}
