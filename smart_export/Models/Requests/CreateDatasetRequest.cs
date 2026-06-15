namespace smart_export.Models.Requests;

public class CreateDatasetRequest : AnamnesisFilterRequest
{
    public string? Name { get; set; }

    public List<string> Fields { get; set; } = [];
}
