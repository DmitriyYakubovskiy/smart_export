using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace smart_export.Migrations
{
    /// <inheritdoc />
    public partial class AddDatasetHistory : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "dataset_column_definitions",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    field_key = table.Column<string>(type: "text", nullable: false),
                    field_label = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_dataset_column_definitions", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "datasets",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    name = table.Column<string>(type: "text", nullable: false),
                    created_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    created_by_user_id = table.Column<string>(type: "text", nullable: false),
                    item_count = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_datasets", x => x.id);
                    table.ForeignKey(
                        name: "FK_datasets_AspNetUsers_created_by_user_id",
                        column: x => x.created_by_user_id,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "dataset_anamneses",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    dataset_id = table.Column<long>(type: "bigint", nullable: false),
                    structured_anamnesis_id = table.Column<long>(type: "bigint", nullable: false),
                    sort_order = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_dataset_anamneses", x => x.id);
                    table.ForeignKey(
                        name: "FK_dataset_anamneses_datasets_dataset_id",
                        column: x => x.dataset_id,
                        principalTable: "datasets",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_dataset_anamneses_structured_anamneses_structured_anamnesis~",
                        column: x => x.structured_anamnesis_id,
                        principalTable: "structured_anamneses",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "dataset_columns",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    dataset_id = table.Column<long>(type: "bigint", nullable: false),
                    column_definition_id = table.Column<int>(type: "integer", nullable: false),
                    sort_order = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_dataset_columns", x => x.id);
                    table.ForeignKey(
                        name: "FK_dataset_columns_dataset_column_definitions_column_definitio~",
                        column: x => x.column_definition_id,
                        principalTable: "dataset_column_definitions",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_dataset_columns_datasets_dataset_id",
                        column: x => x.dataset_id,
                        principalTable: "datasets",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "dataset_column_definitions",
                columns: new[] { "id", "field_key", "field_label" },
                values: new object[,]
                {
                    { 1, "Id", "ID" },
                    { 2, "Disease", "Заболевание" },
                    { 3, "StElevationType", "Тип подъема ST" },
                    { 4, "QWaveType", "Зубец Q" },
                    { 5, "MyocardialInfarctionType", "Тип инфаркта миокарда" },
                    { 6, "Localization", "Локализация" },
                    { 7, "SeverityClass", "Класс тяжести" },
                    { 8, "CagPerformed", "КАГ выполнена" },
                    { 9, "CagResult", "Результат КАГ" },
                    { 10, "CagResultDetailed", "Результат КАГ детализированный" },
                    { 11, "CagDate", "Дата КАГ" },
                    { 12, "Tbca", "ТБКА" },
                    { 13, "InterventionDate", "Дата ТБКА / стентирования" },
                    { 14, "Stenting", "Стентирование" },
                    { 15, "StentType", "Тип стента" },
                    { 16, "InstrumentalStudies", "Инструментальные исследования с результатом" },
                    { 17, "ChestStudies", "Исследования органов грудной клетки" },
                    { 18, "HypertensionDuration", "Длительность АГ" },
                    { 19, "MaxBp", "Максимальное повышение уровня АД" },
                    { 20, "ComfortableBp", "Удовлетворительное самочувствие при АД" },
                    { 21, "TargetBpValue", "Значение целевого АД" },
                    { 22, "TargetBp", "Целевое АД" },
                    { 23, "Medications", "Лекарственные препараты" },
                    { 24, "PastDiseases", "Перенесенные заболевания" },
                    { 25, "Operations", "Операции" },
                    { 26, "DiabetesStatus", "Сахарный диабет" },
                    { 27, "CovidVaccination", "Вакцинация от COVID-19" },
                    { 28, "RhythmDisorders", "Нарушения ритма сердца" },
                    { 29, "ExerciseTolerance", "ТФН" },
                    { 30, "StrokeHistory", "ОНМК" },
                    { 31, "StrokeDate", "Дата ОНМК" },
                    { 32, "AnginaDynamics", "Ангинозные боли в динамике" },
                    { 33, "FluorographyResult", "Флюорография" },
                    { 34, "FamilyHistory", "Наследственный анамнез" },
                    { 35, "SmokingStatus", "Курение" },
                    { 36, "Complaints", "Жалобы" },
                    { 37, "HeightCm", "Рост, см" },
                    { 38, "WeightKg", "Вес, кг" },
                    { 39, "Bmi", "ИМТ" },
                    { 40, "Temperature", "Температура" },
                    { 41, "Spo2", "SpO2" },
                    { 42, "TotalCholesterol", "ОХС" },
                    { 43, "Ldl", "ЛПНП" },
                    { 44, "Hdl", "ЛПВП" },
                    { 45, "Triglycerides", "ТГ" },
                    { 46, "Creatinine", "Креатинин" },
                    { 47, "UricAcid", "Мочевая кислота" },
                    { 48, "Hba1c", "Гликированный гемоглобин" },
                    { 49, "Glucose", "Глюкоза" },
                    { 50, "FreeComment", "Свободный клинический комментарий" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_dataset_anamneses_dataset_id_sort_order",
                table: "dataset_anamneses",
                columns: new[] { "dataset_id", "sort_order" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_dataset_anamneses_dataset_id_structured_anamnesis_id",
                table: "dataset_anamneses",
                columns: new[] { "dataset_id", "structured_anamnesis_id" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_dataset_anamneses_structured_anamnesis_id",
                table: "dataset_anamneses",
                column: "structured_anamnesis_id");

            migrationBuilder.CreateIndex(
                name: "IX_dataset_column_definitions_field_key",
                table: "dataset_column_definitions",
                column: "field_key",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_dataset_columns_column_definition_id",
                table: "dataset_columns",
                column: "column_definition_id");

            migrationBuilder.CreateIndex(
                name: "IX_dataset_columns_dataset_id_sort_order",
                table: "dataset_columns",
                columns: new[] { "dataset_id", "sort_order" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_datasets_created_by_user_id",
                table: "datasets",
                column: "created_by_user_id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "dataset_anamneses");

            migrationBuilder.DropTable(
                name: "dataset_columns");

            migrationBuilder.DropTable(
                name: "dataset_column_definitions");

            migrationBuilder.DropTable(
                name: "datasets");
        }
    }
}
