namespace smart_export.Models.Responses;

public class AnamnesisListItemResponse
{
    public long Id { get; set; }

    public Dictionary<string, object?> Values { get; set; } = [];

    public List<string> InvalidColumns { get; set; } = [];

    public bool RequiresReview { get; set; }

    public bool ReviewApproved { get; set; }

    public DateTime? ReviewApprovedAtUtc { get; set; }
}
