using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using smart_export.Entities;
using smart_export.Services;

namespace smart_export.DataAccess.Contexts;

public class AppDbContext : IdentityDbContext<ApplicationUser>
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<StructuredAnamnesis> StructuredAnamneses { get; set; }
    public DbSet<Dataset> Datasets { get; set; }
    public DbSet<DatasetColumnDefinition> DatasetColumnDefinitions { get; set; }
    public DbSet<DatasetColumn> DatasetColumns { get; set; }
    public DbSet<DatasetAnamnesis> DatasetAnamneses { get; set; }
    public DbSet<DatasetExportJob> DatasetExportJobs { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<StructuredAnamnesis>(entity =>
        {
            entity.ToTable("structured_anamneses");

            entity.HasKey(x => x.Id);

            entity.Property(x => x.Id).HasColumnName("id");
            entity.Property(x => x.PatientCode).HasColumnName("patient_code");
            entity.Property(x => x.AnamnesisDate)
                .HasColumnName("anamnesis_date")
                .HasColumnType("date");
            entity.Property(x => x.Disease).HasColumnName("disease");
            entity.Property(x => x.StElevationType).HasColumnName("st_elevation_type");
            entity.Property(x => x.QWaveType).HasColumnName("q_wave_type");
            entity.Property(x => x.Localization).HasColumnName("localization");
            entity.Property(x => x.SeverityClass).HasColumnName("severity_class");

            entity.Property(x => x.CagPerformed).HasColumnName("cag_performed");
            entity.Property(x => x.CagResult).HasColumnName("cag_result");
            entity.Property(x => x.CagResultDetailed).HasColumnName("cag_result_detailed");
            entity.Property(x => x.CagDate)
                .HasColumnName("cag_date")
                .HasColumnType("date");

            entity.Property(x => x.Tbca).HasColumnName("tbca");
            entity.Property(x => x.InterventionDate)
                .HasColumnName("intervention_date")
                .HasColumnType("date");
            entity.Property(x => x.Stenting).HasColumnName("stenting");
            entity.Property(x => x.StentType).HasColumnName("stent_type");

            entity.Property(x => x.HypertensionDuration).HasColumnName("hypertension_duration");
            entity.Property(x => x.MaxBp).HasColumnName("max_bp");
            entity.Property(x => x.ComfortableBp).HasColumnName("comfortable_bp");
            entity.Property(x => x.TargetBp).HasColumnName("target_bp");

            entity.Property(x => x.DiabetesStatus).HasColumnName("diabetes_status");
            entity.Property(x => x.CovidVaccination).HasColumnName("covid_vaccination");
            entity.Property(x => x.RhythmDisorders).HasColumnName("rhythm_disorders");
            entity.Property(x => x.ExerciseTolerance).HasColumnName("exercise_tolerance");
            entity.Property(x => x.StrokeHistory).HasColumnName("stroke_history");
            entity.Property(x => x.AnginaDynamics).HasColumnName("angina_dynamics");
            entity.Property(x => x.FluorographyResult).HasColumnName("fluorography_result");
            entity.Property(x => x.FamilyHistory).HasColumnName("family_history");
            entity.Property(x => x.SmokingStatus).HasColumnName("smoking_status");
            entity.Property(x => x.Complaints).HasColumnName("complaints");

            entity.Property(x => x.HeightCm).HasColumnName("height_cm");
            entity.Property(x => x.WeightKg).HasColumnName("weight_kg");
            entity.Property(x => x.Temperature).HasColumnName("temperature");
            entity.Property(x => x.Spo2).HasColumnName("spo2");

            entity.Property(x => x.TotalCholesterol).HasColumnName("total_cholesterol");
            entity.Property(x => x.Ldl).HasColumnName("ldl");
            entity.Property(x => x.Hdl).HasColumnName("hdl");
            entity.Property(x => x.Triglycerides).HasColumnName("triglycerides");
            entity.Property(x => x.Creatinine).HasColumnName("creatinine");
            entity.Property(x => x.UricAcid).HasColumnName("uric_acid");
            entity.Property(x => x.Hba1c).HasColumnName("hba1c");
            entity.Property(x => x.Glucose).HasColumnName("glucose");
            entity.Property(x => x.MyocardialInfarctionType)
            .HasColumnName("myocardial_infarction_type");

            entity.Property(x => x.InstrumentalStudies)
                .HasColumnName("instrumental_studies");

            entity.Property(x => x.Medications)
                .HasColumnName("medications");

            entity.Property(x => x.PastDiseases)
                .HasColumnName("past_diseases");

            entity.Property(x => x.Operations)
                .HasColumnName("operations");

            entity.Property(x => x.TargetBpValue)
                .HasColumnName("target_bp_value");

            entity.Property(x => x.ChestStudies)
                .HasColumnName("chest_studies");

            entity.Property(x => x.StrokeDate)
                .HasColumnName("stroke_date")
                .HasColumnType("date");

            entity.Property(x => x.Bmi)
                .HasColumnName("bmi");

            entity.Property(x => x.InvalidColumnsJson).HasColumnName("invalid_columns_json");
            entity.Property(x => x.ReviewApprovedAtUtc)
                .HasColumnName("review_approved_at_utc")
                .HasColumnType("timestamp with time zone");
            entity.Property(x => x.ReviewApprovedByUserId).HasColumnName("review_approved_by_user_id");
            entity.Property(x => x.FreeComment).HasColumnName("free_comment");

            entity.HasOne<ApplicationUser>()
                .WithMany()
                .HasForeignKey(x => x.ReviewApprovedByUserId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Dataset>(entity =>
        {
            entity.ToTable("datasets");

            entity.HasKey(x => x.Id);

            entity.Property(x => x.Id).HasColumnName("id");
            entity.Property(x => x.Name).HasColumnName("name");
            entity.Property(x => x.CreatedAtUtc)
                .HasColumnName("created_at_utc")
                .HasColumnType("timestamp with time zone");
            entity.Property(x => x.CreatedByUserId).HasColumnName("created_by_user_id");
            entity.Property(x => x.ItemCount).HasColumnName("item_count");
            entity.Property(x => x.FilterSnapshotJson).HasColumnName("filter_snapshot_json");
            entity.Property(x => x.GenerationStatus)
                .HasColumnName("generation_status")
                .HasConversion<string>();
            entity.Property(x => x.GenerationProgress).HasColumnName("generation_progress");
            entity.Property(x => x.GenerationMessage).HasColumnName("generation_message");
            entity.Property(x => x.GenerationStartedAtUtc)
                .HasColumnName("generation_started_at_utc")
                .HasColumnType("timestamp with time zone");
            entity.Property(x => x.GenerationCompletedAtUtc)
                .HasColumnName("generation_completed_at_utc")
                .HasColumnType("timestamp with time zone");
            entity.Property(x => x.SourceCsvPath).HasColumnName("source_csv_path");
            entity.Property(x => x.SourceCsvSizeBytes).HasColumnName("source_csv_size_bytes");

            entity.HasOne(x => x.CreatedByUser)
                .WithMany()
                .HasForeignKey(x => x.CreatedByUserId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<DatasetColumnDefinition>(entity =>
        {
            entity.ToTable("dataset_column_definitions");

            entity.HasKey(x => x.Id);

            entity.Property(x => x.Id).HasColumnName("id");
            entity.Property(x => x.FieldKey).HasColumnName("field_key");
            entity.Property(x => x.FieldLabel).HasColumnName("field_label");

            entity.HasIndex(x => x.FieldKey)
                .IsUnique();

            entity.HasData(
                DatasetFieldCatalog.All.Select(x => new DatasetColumnDefinition
                {
                    Id = x.Id,
                    FieldKey = x.FieldKey,
                    FieldLabel = x.FieldLabel
                })
            );
        });

        modelBuilder.Entity<DatasetColumn>(entity =>
        {
            entity.ToTable("dataset_columns");

            entity.HasKey(x => x.Id);

            entity.Property(x => x.Id).HasColumnName("id");
            entity.Property(x => x.DatasetId).HasColumnName("dataset_id");
            entity.Property(x => x.ColumnDefinitionId).HasColumnName("column_definition_id");
            entity.Property(x => x.SortOrder).HasColumnName("sort_order");

            entity.HasOne(x => x.Dataset)
                .WithMany(x => x.Columns)
                .HasForeignKey(x => x.DatasetId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(x => x.ColumnDefinition)
                .WithMany(x => x.DatasetColumns)
                .HasForeignKey(x => x.ColumnDefinitionId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasIndex(x => new { x.DatasetId, x.SortOrder })
                .IsUnique();
        });

        modelBuilder.Entity<DatasetAnamnesis>(entity =>
        {
            entity.ToTable("dataset_anamneses");

            entity.HasKey(x => x.Id);

            entity.Property(x => x.Id).HasColumnName("id");
            entity.Property(x => x.DatasetId).HasColumnName("dataset_id");
            entity.Property(x => x.StructuredAnamnesisId).HasColumnName("structured_anamnesis_id");
            entity.Property(x => x.SortOrder).HasColumnName("sort_order");

            entity.HasOne(x => x.Dataset)
                .WithMany(x => x.Anamneses)
                .HasForeignKey(x => x.DatasetId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(x => x.StructuredAnamnesis)
                .WithMany()
                .HasForeignKey(x => x.StructuredAnamnesisId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasIndex(x => new { x.DatasetId, x.StructuredAnamnesisId })
                .IsUnique();

            entity.HasIndex(x => new { x.DatasetId, x.SortOrder })
                .IsUnique();
        });

        modelBuilder.Entity<DatasetExportJob>(entity =>
        {
            entity.ToTable("dataset_export_jobs");

            entity.HasKey(x => x.Id);

            entity.Property(x => x.Id).HasColumnName("id");
            entity.Property(x => x.DatasetId).HasColumnName("dataset_id");
            entity.Property(x => x.Format)
                .HasColumnName("format")
                .HasConversion<string>();
            entity.Property(x => x.Status)
                .HasColumnName("status")
                .HasConversion<string>();
            entity.Property(x => x.Progress).HasColumnName("progress");
            entity.Property(x => x.Message).HasColumnName("message");
            entity.Property(x => x.RequestedByUserId).HasColumnName("requested_by_user_id");
            entity.Property(x => x.RequestedAtUtc)
                .HasColumnName("requested_at_utc")
                .HasColumnType("timestamp with time zone");
            entity.Property(x => x.StartedAtUtc)
                .HasColumnName("started_at_utc")
                .HasColumnType("timestamp with time zone");
            entity.Property(x => x.CompletedAtUtc)
                .HasColumnName("completed_at_utc")
                .HasColumnType("timestamp with time zone");
            entity.Property(x => x.FilePath).HasColumnName("file_path");
            entity.Property(x => x.FileName).HasColumnName("file_name");
            entity.Property(x => x.FileSizeBytes).HasColumnName("file_size_bytes");

            entity.HasOne(x => x.Dataset)
                .WithMany(x => x.ExportJobs)
                .HasForeignKey(x => x.DatasetId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(x => x.RequestedByUser)
                .WithMany()
                .HasForeignKey(x => x.RequestedByUserId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasIndex(x => new { x.DatasetId, x.RequestedAtUtc });
            entity.HasIndex(x => new { x.Status, x.RequestedAtUtc });
        });
    }
}
