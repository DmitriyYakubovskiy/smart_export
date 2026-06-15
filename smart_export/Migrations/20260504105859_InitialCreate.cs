using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace smart_export.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "structured_anamneses",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    disease = table.Column<string>(type: "text", nullable: true),
                    st_elevation_type = table.Column<string>(type: "text", nullable: true),
                    q_wave_type = table.Column<string>(type: "text", nullable: true),
                    localization = table.Column<string>(type: "text", nullable: true),
                    severity_class = table.Column<string>(type: "text", nullable: true),
                    cag_performed = table.Column<bool>(type: "boolean", nullable: true),
                    cag_result = table.Column<string>(type: "text", nullable: true),
                    cag_result_detailed = table.Column<string>(type: "text", nullable: true),
                    cag_date = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    tbca = table.Column<string>(type: "text", nullable: true),
                    intervention_date = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    stenting = table.Column<string>(type: "text", nullable: true),
                    stent_type = table.Column<string>(type: "text", nullable: true),
                    hypertension_duration = table.Column<string>(type: "text", nullable: true),
                    max_bp = table.Column<string>(type: "text", nullable: true),
                    comfortable_bp = table.Column<string>(type: "text", nullable: true),
                    target_bp = table.Column<string>(type: "text", nullable: true),
                    diabetes_status = table.Column<string>(type: "text", nullable: true),
                    covid_vaccination = table.Column<string>(type: "text", nullable: true),
                    rhythm_disorders = table.Column<string>(type: "text", nullable: true),
                    exercise_tolerance = table.Column<string>(type: "text", nullable: true),
                    stroke_history = table.Column<string>(type: "text", nullable: true),
                    angina_dynamics = table.Column<string>(type: "text", nullable: true),
                    fluorography_result = table.Column<string>(type: "text", nullable: true),
                    family_history = table.Column<string>(type: "text", nullable: true),
                    smoking_status = table.Column<string>(type: "text", nullable: true),
                    complaints = table.Column<string>(type: "text", nullable: true),
                    height_cm = table.Column<decimal>(type: "numeric", nullable: true),
                    weight_kg = table.Column<decimal>(type: "numeric", nullable: true),
                    temperature = table.Column<decimal>(type: "numeric", nullable: true),
                    spo2 = table.Column<decimal>(type: "numeric", nullable: true),
                    total_cholesterol = table.Column<decimal>(type: "numeric", nullable: true),
                    ldl = table.Column<decimal>(type: "numeric", nullable: true),
                    hdl = table.Column<decimal>(type: "numeric", nullable: true),
                    triglycerides = table.Column<decimal>(type: "numeric", nullable: true),
                    creatinine = table.Column<decimal>(type: "numeric", nullable: true),
                    uric_acid = table.Column<decimal>(type: "numeric", nullable: true),
                    hba1c = table.Column<decimal>(type: "numeric", nullable: true),
                    glucose = table.Column<decimal>(type: "numeric", nullable: true),
                    free_comment = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_structured_anamneses", x => x.id);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "structured_anamneses");
        }
    }
}
