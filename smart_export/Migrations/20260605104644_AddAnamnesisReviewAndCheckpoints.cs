using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace smart_export.Migrations
{
    /// <inheritdoc />
    public partial class AddAnamnesisReviewAndCheckpoints : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "anamnesis_date",
                table: "structured_anamneses",
                type: "date",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "invalid_columns_json",
                table: "structured_anamneses",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "patient_code",
                table: "structured_anamneses",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "review_approved_at_utc",
                table: "structured_anamneses",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "review_approved_by_user_id",
                table: "structured_anamneses",
                type: "text",
                nullable: true);

            migrationBuilder.Sql(
                "UPDATE dataset_column_definitions SET field_key = '__tmp__' || id::text;");

            migrationBuilder.UpdateData(
                table: "dataset_column_definitions",
                keyColumn: "id",
                keyValue: 2,
                columns: new[] { "field_key", "field_label" },
                values: new object[] { "PatientCode", "Код пациента" });

            migrationBuilder.UpdateData(
                table: "dataset_column_definitions",
                keyColumn: "id",
                keyValue: 3,
                columns: new[] { "field_key", "field_label" },
                values: new object[] { "AnamnesisDate", "Дата анамнеза" });

            migrationBuilder.UpdateData(
                table: "dataset_column_definitions",
                keyColumn: "id",
                keyValue: 4,
                columns: new[] { "field_key", "field_label" },
                values: new object[] { "Disease", "Заболевание" });

            migrationBuilder.UpdateData(
                table: "dataset_column_definitions",
                keyColumn: "id",
                keyValue: 5,
                columns: new[] { "field_key", "field_label" },
                values: new object[] { "StElevationType", "Тип подъема ST" });

            migrationBuilder.UpdateData(
                table: "dataset_column_definitions",
                keyColumn: "id",
                keyValue: 6,
                columns: new[] { "field_key", "field_label" },
                values: new object[] { "QWaveType", "Зубец Q" });

            migrationBuilder.UpdateData(
                table: "dataset_column_definitions",
                keyColumn: "id",
                keyValue: 7,
                columns: new[] { "field_key", "field_label" },
                values: new object[] { "MyocardialInfarctionType", "Тип инфаркта миокарда" });

            migrationBuilder.UpdateData(
                table: "dataset_column_definitions",
                keyColumn: "id",
                keyValue: 8,
                columns: new[] { "field_key", "field_label" },
                values: new object[] { "Localization", "Локализация" });

            migrationBuilder.UpdateData(
                table: "dataset_column_definitions",
                keyColumn: "id",
                keyValue: 9,
                columns: new[] { "field_key", "field_label" },
                values: new object[] { "SeverityClass", "Класс тяжести" });

            migrationBuilder.UpdateData(
                table: "dataset_column_definitions",
                keyColumn: "id",
                keyValue: 10,
                columns: new[] { "field_key", "field_label" },
                values: new object[] { "CagPerformed", "КАГ выполнена" });

            migrationBuilder.UpdateData(
                table: "dataset_column_definitions",
                keyColumn: "id",
                keyValue: 11,
                columns: new[] { "field_key", "field_label" },
                values: new object[] { "CagResult", "Результат КАГ" });

            migrationBuilder.UpdateData(
                table: "dataset_column_definitions",
                keyColumn: "id",
                keyValue: 12,
                columns: new[] { "field_key", "field_label" },
                values: new object[] { "CagResultDetailed", "Результат КАГ детализированный" });

            migrationBuilder.UpdateData(
                table: "dataset_column_definitions",
                keyColumn: "id",
                keyValue: 13,
                columns: new[] { "field_key", "field_label" },
                values: new object[] { "CagDate", "Дата КАГ" });

            migrationBuilder.UpdateData(
                table: "dataset_column_definitions",
                keyColumn: "id",
                keyValue: 14,
                columns: new[] { "field_key", "field_label" },
                values: new object[] { "Tbca", "ТБКА" });

            migrationBuilder.UpdateData(
                table: "dataset_column_definitions",
                keyColumn: "id",
                keyValue: 15,
                columns: new[] { "field_key", "field_label" },
                values: new object[] { "InterventionDate", "Дата ТБКА / стентирования" });

            migrationBuilder.UpdateData(
                table: "dataset_column_definitions",
                keyColumn: "id",
                keyValue: 16,
                columns: new[] { "field_key", "field_label" },
                values: new object[] { "Stenting", "Стентирование" });

            migrationBuilder.UpdateData(
                table: "dataset_column_definitions",
                keyColumn: "id",
                keyValue: 17,
                columns: new[] { "field_key", "field_label" },
                values: new object[] { "StentType", "Тип стента" });

            migrationBuilder.UpdateData(
                table: "dataset_column_definitions",
                keyColumn: "id",
                keyValue: 18,
                columns: new[] { "field_key", "field_label" },
                values: new object[] { "InstrumentalStudies", "Инструментальные исследования с результатом" });

            migrationBuilder.UpdateData(
                table: "dataset_column_definitions",
                keyColumn: "id",
                keyValue: 19,
                columns: new[] { "field_key", "field_label" },
                values: new object[] { "ChestStudies", "Исследования органов грудной клетки" });

            migrationBuilder.UpdateData(
                table: "dataset_column_definitions",
                keyColumn: "id",
                keyValue: 20,
                columns: new[] { "field_key", "field_label" },
                values: new object[] { "FluorographyResult", "Флюорография" });

            migrationBuilder.UpdateData(
                table: "dataset_column_definitions",
                keyColumn: "id",
                keyValue: 21,
                columns: new[] { "field_key", "field_label" },
                values: new object[] { "HypertensionDuration", "Длительность АГ" });

            migrationBuilder.UpdateData(
                table: "dataset_column_definitions",
                keyColumn: "id",
                keyValue: 22,
                columns: new[] { "field_key", "field_label" },
                values: new object[] { "MaxBp", "Максимальное повышение уровня АД" });

            migrationBuilder.UpdateData(
                table: "dataset_column_definitions",
                keyColumn: "id",
                keyValue: 23,
                columns: new[] { "field_key", "field_label" },
                values: new object[] { "ComfortableBp", "Удовлетворительное самочувствие при АД" });

            migrationBuilder.UpdateData(
                table: "dataset_column_definitions",
                keyColumn: "id",
                keyValue: 24,
                columns: new[] { "field_key", "field_label" },
                values: new object[] { "TargetBpValue", "Значение целевого АД" });

            migrationBuilder.UpdateData(
                table: "dataset_column_definitions",
                keyColumn: "id",
                keyValue: 25,
                columns: new[] { "field_key", "field_label" },
                values: new object[] { "TargetBp", "Целевое АД" });

            migrationBuilder.UpdateData(
                table: "dataset_column_definitions",
                keyColumn: "id",
                keyValue: 26,
                columns: new[] { "field_key", "field_label" },
                values: new object[] { "Medications", "Лекарственные препараты" });

            migrationBuilder.UpdateData(
                table: "dataset_column_definitions",
                keyColumn: "id",
                keyValue: 27,
                columns: new[] { "field_key", "field_label" },
                values: new object[] { "PastDiseases", "Перенесенные заболевания" });

            migrationBuilder.UpdateData(
                table: "dataset_column_definitions",
                keyColumn: "id",
                keyValue: 28,
                columns: new[] { "field_key", "field_label" },
                values: new object[] { "DiabetesStatus", "Сахарный диабет" });

            migrationBuilder.UpdateData(
                table: "dataset_column_definitions",
                keyColumn: "id",
                keyValue: 29,
                columns: new[] { "field_key", "field_label" },
                values: new object[] { "CovidVaccination", "Вакцинация от COVID-19" });

            migrationBuilder.UpdateData(
                table: "dataset_column_definitions",
                keyColumn: "id",
                keyValue: 32,
                columns: new[] { "field_key", "field_label" },
                values: new object[] { "Operations", "Операции" });

            migrationBuilder.UpdateData(
                table: "dataset_column_definitions",
                keyColumn: "id",
                keyValue: 33,
                columns: new[] { "field_key", "field_label" },
                values: new object[] { "FamilyHistory", "Наследственный анамнез" });

            migrationBuilder.UpdateData(
                table: "dataset_column_definitions",
                keyColumn: "id",
                keyValue: 34,
                columns: new[] { "field_key", "field_label" },
                values: new object[] { "RhythmDisorders", "Нарушения ритма сердца" });

            migrationBuilder.UpdateData(
                table: "dataset_column_definitions",
                keyColumn: "id",
                keyValue: 35,
                columns: new[] { "field_key", "field_label" },
                values: new object[] { "ExerciseTolerance", "ТФН" });

            migrationBuilder.UpdateData(
                table: "dataset_column_definitions",
                keyColumn: "id",
                keyValue: 36,
                columns: new[] { "field_key", "field_label" },
                values: new object[] { "AnginaDynamics", "Ангинозные боли в динамике" });

            migrationBuilder.UpdateData(
                table: "dataset_column_definitions",
                keyColumn: "id",
                keyValue: 37,
                columns: new[] { "field_key", "field_label" },
                values: new object[] { "Complaints", "Жалобы" });

            migrationBuilder.UpdateData(
                table: "dataset_column_definitions",
                keyColumn: "id",
                keyValue: 38,
                columns: new[] { "field_key", "field_label" },
                values: new object[] { "SmokingStatus", "Курение" });

            migrationBuilder.UpdateData(
                table: "dataset_column_definitions",
                keyColumn: "id",
                keyValue: 39,
                columns: new[] { "field_key", "field_label" },
                values: new object[] { "HeightCm", "Рост, см" });

            migrationBuilder.UpdateData(
                table: "dataset_column_definitions",
                keyColumn: "id",
                keyValue: 40,
                columns: new[] { "field_key", "field_label" },
                values: new object[] { "WeightKg", "Вес, кг" });

            migrationBuilder.UpdateData(
                table: "dataset_column_definitions",
                keyColumn: "id",
                keyValue: 41,
                columns: new[] { "field_key", "field_label" },
                values: new object[] { "Bmi", "ИМТ" });

            migrationBuilder.UpdateData(
                table: "dataset_column_definitions",
                keyColumn: "id",
                keyValue: 42,
                columns: new[] { "field_key", "field_label" },
                values: new object[] { "Temperature", "Температура" });

            migrationBuilder.UpdateData(
                table: "dataset_column_definitions",
                keyColumn: "id",
                keyValue: 43,
                columns: new[] { "field_key", "field_label" },
                values: new object[] { "Spo2", "SpO2" });

            migrationBuilder.UpdateData(
                table: "dataset_column_definitions",
                keyColumn: "id",
                keyValue: 44,
                columns: new[] { "field_key", "field_label" },
                values: new object[] { "TotalCholesterol", "ОХС" });

            migrationBuilder.UpdateData(
                table: "dataset_column_definitions",
                keyColumn: "id",
                keyValue: 45,
                columns: new[] { "field_key", "field_label" },
                values: new object[] { "Ldl", "ЛПНП" });

            migrationBuilder.UpdateData(
                table: "dataset_column_definitions",
                keyColumn: "id",
                keyValue: 46,
                columns: new[] { "field_key", "field_label" },
                values: new object[] { "Hdl", "ЛПВП" });

            migrationBuilder.UpdateData(
                table: "dataset_column_definitions",
                keyColumn: "id",
                keyValue: 47,
                columns: new[] { "field_key", "field_label" },
                values: new object[] { "Triglycerides", "ТГ" });

            migrationBuilder.UpdateData(
                table: "dataset_column_definitions",
                keyColumn: "id",
                keyValue: 48,
                columns: new[] { "field_key", "field_label" },
                values: new object[] { "Creatinine", "Креатинин" });

            migrationBuilder.UpdateData(
                table: "dataset_column_definitions",
                keyColumn: "id",
                keyValue: 49,
                columns: new[] { "field_key", "field_label" },
                values: new object[] { "UricAcid", "Мочевая кислота" });

            migrationBuilder.UpdateData(
                table: "dataset_column_definitions",
                keyColumn: "id",
                keyValue: 50,
                columns: new[] { "field_key", "field_label" },
                values: new object[] { "Hba1c", "Гликированный гемоглобин" });

            migrationBuilder.InsertData(
                table: "dataset_column_definitions",
                columns: new[] { "id", "field_key", "field_label" },
                values: new object[,]
                {
                    { 51, "Glucose", "Глюкоза" },
                    { 52, "FreeComment", "Свободный клинический комментарий" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_structured_anamneses_review_approved_by_user_id",
                table: "structured_anamneses",
                column: "review_approved_by_user_id");

            migrationBuilder.AddForeignKey(
                name: "FK_structured_anamneses_AspNetUsers_review_approved_by_user_id",
                table: "structured_anamneses",
                column: "review_approved_by_user_id",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_structured_anamneses_AspNetUsers_review_approved_by_user_id",
                table: "structured_anamneses");

            migrationBuilder.DropIndex(
                name: "IX_structured_anamneses_review_approved_by_user_id",
                table: "structured_anamneses");

            migrationBuilder.DeleteData(
                table: "dataset_column_definitions",
                keyColumn: "id",
                keyValue: 51);

            migrationBuilder.DeleteData(
                table: "dataset_column_definitions",
                keyColumn: "id",
                keyValue: 52);

            migrationBuilder.DropColumn(
                name: "anamnesis_date",
                table: "structured_anamneses");

            migrationBuilder.DropColumn(
                name: "invalid_columns_json",
                table: "structured_anamneses");

            migrationBuilder.DropColumn(
                name: "patient_code",
                table: "structured_anamneses");

            migrationBuilder.DropColumn(
                name: "review_approved_at_utc",
                table: "structured_anamneses");

            migrationBuilder.DropColumn(
                name: "review_approved_by_user_id",
                table: "structured_anamneses");

            migrationBuilder.Sql(
                "UPDATE dataset_column_definitions SET field_key = '__tmp_down__' || id::text;");

            migrationBuilder.UpdateData(
                table: "dataset_column_definitions",
                keyColumn: "id",
                keyValue: 2,
                columns: new[] { "field_key", "field_label" },
                values: new object[] { "Disease", "Заболевание" });

            migrationBuilder.UpdateData(
                table: "dataset_column_definitions",
                keyColumn: "id",
                keyValue: 3,
                columns: new[] { "field_key", "field_label" },
                values: new object[] { "StElevationType", "Тип подъема ST" });

            migrationBuilder.UpdateData(
                table: "dataset_column_definitions",
                keyColumn: "id",
                keyValue: 4,
                columns: new[] { "field_key", "field_label" },
                values: new object[] { "QWaveType", "Зубец Q" });

            migrationBuilder.UpdateData(
                table: "dataset_column_definitions",
                keyColumn: "id",
                keyValue: 5,
                columns: new[] { "field_key", "field_label" },
                values: new object[] { "MyocardialInfarctionType", "Тип инфаркта миокарда" });

            migrationBuilder.UpdateData(
                table: "dataset_column_definitions",
                keyColumn: "id",
                keyValue: 6,
                columns: new[] { "field_key", "field_label" },
                values: new object[] { "Localization", "Локализация" });

            migrationBuilder.UpdateData(
                table: "dataset_column_definitions",
                keyColumn: "id",
                keyValue: 7,
                columns: new[] { "field_key", "field_label" },
                values: new object[] { "SeverityClass", "Класс тяжести" });

            migrationBuilder.UpdateData(
                table: "dataset_column_definitions",
                keyColumn: "id",
                keyValue: 8,
                columns: new[] { "field_key", "field_label" },
                values: new object[] { "CagPerformed", "КАГ выполнена" });

            migrationBuilder.UpdateData(
                table: "dataset_column_definitions",
                keyColumn: "id",
                keyValue: 9,
                columns: new[] { "field_key", "field_label" },
                values: new object[] { "CagResult", "Результат КАГ" });

            migrationBuilder.UpdateData(
                table: "dataset_column_definitions",
                keyColumn: "id",
                keyValue: 10,
                columns: new[] { "field_key", "field_label" },
                values: new object[] { "CagResultDetailed", "Результат КАГ детализированный" });

            migrationBuilder.UpdateData(
                table: "dataset_column_definitions",
                keyColumn: "id",
                keyValue: 11,
                columns: new[] { "field_key", "field_label" },
                values: new object[] { "CagDate", "Дата КАГ" });

            migrationBuilder.UpdateData(
                table: "dataset_column_definitions",
                keyColumn: "id",
                keyValue: 12,
                columns: new[] { "field_key", "field_label" },
                values: new object[] { "Tbca", "ТБКА" });

            migrationBuilder.UpdateData(
                table: "dataset_column_definitions",
                keyColumn: "id",
                keyValue: 13,
                columns: new[] { "field_key", "field_label" },
                values: new object[] { "InterventionDate", "Дата ТБКА / стентирования" });

            migrationBuilder.UpdateData(
                table: "dataset_column_definitions",
                keyColumn: "id",
                keyValue: 14,
                columns: new[] { "field_key", "field_label" },
                values: new object[] { "Stenting", "Стентирование" });

            migrationBuilder.UpdateData(
                table: "dataset_column_definitions",
                keyColumn: "id",
                keyValue: 15,
                columns: new[] { "field_key", "field_label" },
                values: new object[] { "StentType", "Тип стента" });

            migrationBuilder.UpdateData(
                table: "dataset_column_definitions",
                keyColumn: "id",
                keyValue: 16,
                columns: new[] { "field_key", "field_label" },
                values: new object[] { "InstrumentalStudies", "Инструментальные исследования с результатом" });

            migrationBuilder.UpdateData(
                table: "dataset_column_definitions",
                keyColumn: "id",
                keyValue: 17,
                columns: new[] { "field_key", "field_label" },
                values: new object[] { "ChestStudies", "Исследования органов грудной клетки" });

            migrationBuilder.UpdateData(
                table: "dataset_column_definitions",
                keyColumn: "id",
                keyValue: 18,
                columns: new[] { "field_key", "field_label" },
                values: new object[] { "HypertensionDuration", "Длительность АГ" });

            migrationBuilder.UpdateData(
                table: "dataset_column_definitions",
                keyColumn: "id",
                keyValue: 19,
                columns: new[] { "field_key", "field_label" },
                values: new object[] { "MaxBp", "Максимальное повышение уровня АД" });

            migrationBuilder.UpdateData(
                table: "dataset_column_definitions",
                keyColumn: "id",
                keyValue: 20,
                columns: new[] { "field_key", "field_label" },
                values: new object[] { "ComfortableBp", "Удовлетворительное самочувствие при АД" });

            migrationBuilder.UpdateData(
                table: "dataset_column_definitions",
                keyColumn: "id",
                keyValue: 21,
                columns: new[] { "field_key", "field_label" },
                values: new object[] { "TargetBpValue", "Значение целевого АД" });

            migrationBuilder.UpdateData(
                table: "dataset_column_definitions",
                keyColumn: "id",
                keyValue: 22,
                columns: new[] { "field_key", "field_label" },
                values: new object[] { "TargetBp", "Целевое АД" });

            migrationBuilder.UpdateData(
                table: "dataset_column_definitions",
                keyColumn: "id",
                keyValue: 23,
                columns: new[] { "field_key", "field_label" },
                values: new object[] { "Medications", "Лекарственные препараты" });

            migrationBuilder.UpdateData(
                table: "dataset_column_definitions",
                keyColumn: "id",
                keyValue: 24,
                columns: new[] { "field_key", "field_label" },
                values: new object[] { "PastDiseases", "Перенесенные заболевания" });

            migrationBuilder.UpdateData(
                table: "dataset_column_definitions",
                keyColumn: "id",
                keyValue: 25,
                columns: new[] { "field_key", "field_label" },
                values: new object[] { "Operations", "Операции" });

            migrationBuilder.UpdateData(
                table: "dataset_column_definitions",
                keyColumn: "id",
                keyValue: 26,
                columns: new[] { "field_key", "field_label" },
                values: new object[] { "DiabetesStatus", "Сахарный диабет" });

            migrationBuilder.UpdateData(
                table: "dataset_column_definitions",
                keyColumn: "id",
                keyValue: 27,
                columns: new[] { "field_key", "field_label" },
                values: new object[] { "CovidVaccination", "Вакцинация от COVID-19" });

            migrationBuilder.UpdateData(
                table: "dataset_column_definitions",
                keyColumn: "id",
                keyValue: 28,
                columns: new[] { "field_key", "field_label" },
                values: new object[] { "RhythmDisorders", "Нарушения ритма сердца" });

            migrationBuilder.UpdateData(
                table: "dataset_column_definitions",
                keyColumn: "id",
                keyValue: 29,
                columns: new[] { "field_key", "field_label" },
                values: new object[] { "ExerciseTolerance", "ТФН" });

            migrationBuilder.UpdateData(
                table: "dataset_column_definitions",
                keyColumn: "id",
                keyValue: 32,
                columns: new[] { "field_key", "field_label" },
                values: new object[] { "AnginaDynamics", "Ангинозные боли в динамике" });

            migrationBuilder.UpdateData(
                table: "dataset_column_definitions",
                keyColumn: "id",
                keyValue: 33,
                columns: new[] { "field_key", "field_label" },
                values: new object[] { "FluorographyResult", "Флюорография" });

            migrationBuilder.UpdateData(
                table: "dataset_column_definitions",
                keyColumn: "id",
                keyValue: 34,
                columns: new[] { "field_key", "field_label" },
                values: new object[] { "FamilyHistory", "Наследственный анамнез" });

            migrationBuilder.UpdateData(
                table: "dataset_column_definitions",
                keyColumn: "id",
                keyValue: 35,
                columns: new[] { "field_key", "field_label" },
                values: new object[] { "SmokingStatus", "Курение" });

            migrationBuilder.UpdateData(
                table: "dataset_column_definitions",
                keyColumn: "id",
                keyValue: 36,
                columns: new[] { "field_key", "field_label" },
                values: new object[] { "Complaints", "Жалобы" });

            migrationBuilder.UpdateData(
                table: "dataset_column_definitions",
                keyColumn: "id",
                keyValue: 37,
                columns: new[] { "field_key", "field_label" },
                values: new object[] { "HeightCm", "Рост, см" });

            migrationBuilder.UpdateData(
                table: "dataset_column_definitions",
                keyColumn: "id",
                keyValue: 38,
                columns: new[] { "field_key", "field_label" },
                values: new object[] { "WeightKg", "Вес, кг" });

            migrationBuilder.UpdateData(
                table: "dataset_column_definitions",
                keyColumn: "id",
                keyValue: 39,
                columns: new[] { "field_key", "field_label" },
                values: new object[] { "Bmi", "ИМТ" });

            migrationBuilder.UpdateData(
                table: "dataset_column_definitions",
                keyColumn: "id",
                keyValue: 40,
                columns: new[] { "field_key", "field_label" },
                values: new object[] { "Temperature", "Температура" });

            migrationBuilder.UpdateData(
                table: "dataset_column_definitions",
                keyColumn: "id",
                keyValue: 41,
                columns: new[] { "field_key", "field_label" },
                values: new object[] { "Spo2", "SpO2" });

            migrationBuilder.UpdateData(
                table: "dataset_column_definitions",
                keyColumn: "id",
                keyValue: 42,
                columns: new[] { "field_key", "field_label" },
                values: new object[] { "TotalCholesterol", "ОХС" });

            migrationBuilder.UpdateData(
                table: "dataset_column_definitions",
                keyColumn: "id",
                keyValue: 43,
                columns: new[] { "field_key", "field_label" },
                values: new object[] { "Ldl", "ЛПНП" });

            migrationBuilder.UpdateData(
                table: "dataset_column_definitions",
                keyColumn: "id",
                keyValue: 44,
                columns: new[] { "field_key", "field_label" },
                values: new object[] { "Hdl", "ЛПВП" });

            migrationBuilder.UpdateData(
                table: "dataset_column_definitions",
                keyColumn: "id",
                keyValue: 45,
                columns: new[] { "field_key", "field_label" },
                values: new object[] { "Triglycerides", "ТГ" });

            migrationBuilder.UpdateData(
                table: "dataset_column_definitions",
                keyColumn: "id",
                keyValue: 46,
                columns: new[] { "field_key", "field_label" },
                values: new object[] { "Creatinine", "Креатинин" });

            migrationBuilder.UpdateData(
                table: "dataset_column_definitions",
                keyColumn: "id",
                keyValue: 47,
                columns: new[] { "field_key", "field_label" },
                values: new object[] { "UricAcid", "Мочевая кислота" });

            migrationBuilder.UpdateData(
                table: "dataset_column_definitions",
                keyColumn: "id",
                keyValue: 48,
                columns: new[] { "field_key", "field_label" },
                values: new object[] { "Hba1c", "Гликированный гемоглобин" });

            migrationBuilder.UpdateData(
                table: "dataset_column_definitions",
                keyColumn: "id",
                keyValue: 49,
                columns: new[] { "field_key", "field_label" },
                values: new object[] { "Glucose", "Глюкоза" });

            migrationBuilder.UpdateData(
                table: "dataset_column_definitions",
                keyColumn: "id",
                keyValue: 50,
                columns: new[] { "field_key", "field_label" },
                values: new object[] { "FreeComment", "Свободный клинический комментарий" });
        }
    }
}
