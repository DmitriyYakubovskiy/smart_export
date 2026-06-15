using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace smart_export.Migrations
{
    /// <inheritdoc />
    public partial class AddDatasetProcessingPipeline : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "filter_snapshot_json",
                table: "datasets",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<DateTime>(
                name: "generation_completed_at_utc",
                table: "datasets",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "generation_message",
                table: "datasets",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "generation_progress",
                table: "datasets",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "generation_started_at_utc",
                table: "datasets",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "generation_status",
                table: "datasets",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "source_csv_path",
                table: "datasets",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<long>(
                name: "source_csv_size_bytes",
                table: "datasets",
                type: "bigint",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "dataset_export_jobs",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    dataset_id = table.Column<long>(type: "bigint", nullable: false),
                    format = table.Column<string>(type: "text", nullable: false),
                    status = table.Column<string>(type: "text", nullable: false),
                    progress = table.Column<int>(type: "integer", nullable: false),
                    message = table.Column<string>(type: "text", nullable: true),
                    requested_by_user_id = table.Column<string>(type: "text", nullable: false),
                    requested_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    started_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    completed_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    file_path = table.Column<string>(type: "text", nullable: true),
                    file_name = table.Column<string>(type: "text", nullable: true),
                    file_size_bytes = table.Column<long>(type: "bigint", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_dataset_export_jobs", x => x.id);
                    table.ForeignKey(
                        name: "FK_dataset_export_jobs_AspNetUsers_requested_by_user_id",
                        column: x => x.requested_by_user_id,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_dataset_export_jobs_datasets_dataset_id",
                        column: x => x.dataset_id,
                        principalTable: "datasets",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_dataset_export_jobs_dataset_id_requested_at_utc",
                table: "dataset_export_jobs",
                columns: new[] { "dataset_id", "requested_at_utc" });

            migrationBuilder.CreateIndex(
                name: "IX_dataset_export_jobs_requested_by_user_id",
                table: "dataset_export_jobs",
                column: "requested_by_user_id");

            migrationBuilder.CreateIndex(
                name: "IX_dataset_export_jobs_status_requested_at_utc",
                table: "dataset_export_jobs",
                columns: new[] { "status", "requested_at_utc" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "dataset_export_jobs");

            migrationBuilder.DropColumn(
                name: "filter_snapshot_json",
                table: "datasets");

            migrationBuilder.DropColumn(
                name: "generation_completed_at_utc",
                table: "datasets");

            migrationBuilder.DropColumn(
                name: "generation_message",
                table: "datasets");

            migrationBuilder.DropColumn(
                name: "generation_progress",
                table: "datasets");

            migrationBuilder.DropColumn(
                name: "generation_started_at_utc",
                table: "datasets");

            migrationBuilder.DropColumn(
                name: "generation_status",
                table: "datasets");

            migrationBuilder.DropColumn(
                name: "source_csv_path",
                table: "datasets");

            migrationBuilder.DropColumn(
                name: "source_csv_size_bytes",
                table: "datasets");
        }
    }
}
