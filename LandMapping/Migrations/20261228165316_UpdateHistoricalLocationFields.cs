using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LandMapping.Migrations
{
    /// <inheritdoc />
    public partial class UpdateHistoricalLocationFields : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "OldAreaName",
                table: "HistoricalAreas");

            migrationBuilder.AlterColumn<string>(
                name: "OldMunicipalityName",
                table: "HistoricalAreas",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(150)",
                oldMaxLength: 150,
                oldNullable: true);

            migrationBuilder.AddColumn<string>(
                name: "District",
                table: "HistoricalAreas",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "OldWardNumber",
                table: "HistoricalAreas",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "District",
                table: "HistoricalAreas");

            migrationBuilder.DropColumn(
                name: "OldWardNumber",
                table: "HistoricalAreas");

            migrationBuilder.AlterColumn<string>(
                name: "OldMunicipalityName",
                table: "HistoricalAreas",
                type: "nvarchar(150)",
                maxLength: 150,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100);

            migrationBuilder.AddColumn<string>(
                name: "OldAreaName",
                table: "HistoricalAreas",
                type: "nvarchar(150)",
                maxLength: 150,
                nullable: false,
                defaultValue: "");
            // Note: The default value for OldAreaName is set to an empty string to avoid issues with existing records during the migration.
        }
    }
}
