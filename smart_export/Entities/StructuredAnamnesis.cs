namespace smart_export.Entities;

public class StructuredAnamnesis
{
    public long Id { get; set; }

    public string? PatientCode { get; set; }
    public DateTime? AnamnesisDate { get; set; }

    public string? Disease { get; set; }
    public string? StElevationType { get; set; }
    public string? QWaveType { get; set; }
    public string? MyocardialInfarctionType { get; set; }
    public string? Localization { get; set; }
    public string? SeverityClass { get; set; }

    public bool? CagPerformed { get; set; }
    public string? CagResult { get; set; }
    public string? CagResultDetailed { get; set; }
    public DateTime? CagDate { get; set; }

    public string? Tbca { get; set; }
    public DateTime? InterventionDate { get; set; }
    public string? Stenting { get; set; }
    public string? StentType { get; set; }

    public string? InstrumentalStudies { get; set; }

    public string? HypertensionDuration { get; set; }
    public string? MaxBp { get; set; }
    public string? ComfortableBp { get; set; }
    public string? TargetBpValue { get; set; }
    public string? TargetBp { get; set; }

    public string? Medications { get; set; }
    public string? PastDiseases { get; set; }
    public string? Operations { get; set; }

    public string? DiabetesStatus { get; set; }
    public string? CovidVaccination { get; set; }
    public string? RhythmDisorders { get; set; }
    public string? ExerciseTolerance { get; set; }
    public string? StrokeHistory { get; set; }
    public DateTime? StrokeDate { get; set; }
    public string? AnginaDynamics { get; set; }

    public string? FluorographyResult { get; set; }
    public string? ChestStudies { get; set; }

    public string? FamilyHistory { get; set; }
    public string? SmokingStatus { get; set; }
    public string? Complaints { get; set; }

    public decimal? HeightCm { get; set; }
    public decimal? WeightKg { get; set; }
    public decimal? Bmi { get; set; }
    public decimal? Temperature { get; set; }
    public decimal? Spo2 { get; set; }

    public decimal? TotalCholesterol { get; set; }
    public decimal? Ldl { get; set; }
    public decimal? Hdl { get; set; }
    public decimal? Triglycerides { get; set; }
    public decimal? Creatinine { get; set; }
    public decimal? UricAcid { get; set; }
    public decimal? Hba1c { get; set; }
    public decimal? Glucose { get; set; }

    public string? InvalidColumnsJson { get; set; }
    public DateTime? ReviewApprovedAtUtc { get; set; }
    public string? ReviewApprovedByUserId { get; set; }

    public string? FreeComment { get; set; }
}
