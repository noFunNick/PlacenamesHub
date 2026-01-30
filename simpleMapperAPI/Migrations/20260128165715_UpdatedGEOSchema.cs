using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace simpleMapperAPI.Migrations
{
    /// <inheritdoc />
    public partial class UpdatedGEOSchema : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<float>(
                name: "Latitude",
                table: "GeographicFeatures",
                type: "real",
                nullable: false,
                defaultValue: 0f);

            migrationBuilder.AddColumn<float>(
                name: "Longitude",
                table: "GeographicFeatures",
                type: "real",
                nullable: false,
                defaultValue: 0f);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Latitude",
                table: "GeographicFeatures");

            migrationBuilder.DropColumn(
                name: "Longitude",
                table: "GeographicFeatures");
        }
    }
}
