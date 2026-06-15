using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace smart_export.Migrations
{
    /// <inheritdoc />
    public partial class AddSchemaFieldsToStructuredAnamnesis : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "bmi",
                table: "structured_anamneses",
                type: "numeric",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "chest_studies",
                table: "structured_anamneses",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "instrumental_studies",
                table: "structured_anamneses",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "medications",
                table: "structured_anamneses",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "myocardial_infarction_type",
                table: "structured_anamneses",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "operations",
                table: "structured_anamneses",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "past_diseases",
                table: "structured_anamneses",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "stroke_date",
                table: "structured_anamneses",
                type: "date",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "target_bp_value",
                table: "structured_anamneses",
                type: "text",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "bmi",
                table: "structured_anamneses");

            migrationBuilder.DropColumn(
                name: "chest_studies",
                table: "structured_anamneses");

            migrationBuilder.DropColumn(
                name: "instrumental_studies",
                table: "structured_anamneses");

            migrationBuilder.DropColumn(
                name: "medications",
                table: "structured_anamneses");

            migrationBuilder.DropColumn(
                name: "myocardial_infarction_type",
                table: "structured_anamneses");

            migrationBuilder.DropColumn(
                name: "operations",
                table: "structured_anamneses");

            migrationBuilder.DropColumn(
                name: "past_diseases",
                table: "structured_anamneses");

            migrationBuilder.DropColumn(
                name: "stroke_date",
                table: "structured_anamneses");

            migrationBuilder.DropColumn(
                name: "target_bp_value",
                table: "structured_anamneses");
        }
    }
}
