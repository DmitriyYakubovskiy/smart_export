namespace smart_export.Models.Responses;

public class DatasetPreviewResponse
{
    public List<string> Headers { get; set; } = [];

    public List<List<string>> Rows { get; set; } = [];

    public int PreviewRowCount { get; set; }
}
