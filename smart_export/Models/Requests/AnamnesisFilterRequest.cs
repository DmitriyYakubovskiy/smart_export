namespace smart_export.Models.Requests;

public class AnamnesisFilterRequest
{
    public string? Disease { get; set; }
    public string? StElevationType { get; set; }
    public string? QWaveType { get; set; }
    public string? MyocardialInfarctionType { get; set; }
    public string? Localization { get; set; }
    public string? SeverityClass { get; set; }

    public bool? CagPerformed { get; set; }
    public string? CagResult { get; set; }

    public DateTime? CagDateFrom { get; set; }
    public DateTime? CagDateTo { get; set; }

    public string? MaxBp { get; set; }

    public decimal? CreatinineFrom { get; set; }
    public decimal? CreatinineTo { get; set; }

    public decimal? GlucoseFrom { get; set; }
    public decimal? GlucoseTo { get; set; }

    public string? SearchText { get; set; }

    public DateTime? DateFrom { get; set; }

    public DateTime? DateTo { get; set; }

    public string CheckpointMode { get; set; } = "ALL";

    public int? MinIntervalDays { get; set; }

    public int? PeriodMonths { get; set; }

    public int? ToleranceDays { get; set; }

    public int? AllowedMissingPoints { get; set; }

    public bool OnlyInvalid { get; set; }

    public List<FieldFilterRequest> FieldFilters { get; set; } = new();

    public int Page { get; set; } = 1;

    public int PageSize { get; set; } = 20;
}

public class FieldFilterRequest
{
    public string FieldKey { get; set; } = "";

    public string Operator { get; set; } = "contains";

    public string? Value { get; set; }

    public string? ValueTo { get; set; }
}
