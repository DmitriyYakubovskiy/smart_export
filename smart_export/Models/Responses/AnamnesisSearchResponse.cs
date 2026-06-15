namespace smart_export.Models.Responses;

public class AnamnesisSearchResponse
{
    public int TotalCount { get; set; }

    public int Page { get; set; }

    public int PageSize { get; set; }

    public List<AnamnesisListItemResponse> Items { get; set; } = [];
}
