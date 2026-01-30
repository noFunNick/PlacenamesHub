using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace simpleMapperAPI.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "GeographicFeatures",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    GazId = table.Column<int>(type: "int", nullable: false),
                    FeatureName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Class = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    County = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    State = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Map = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GeographicFeatures", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_GeographicFeatures_FeatureName",
                table: "GeographicFeatures",
                column: "FeatureName");

            migrationBuilder.CreateIndex(
                name: "IX_GeographicFeatures_GazId",
                table: "GeographicFeatures",
                column: "GazId");

            migrationBuilder.CreateIndex(
                name: "IX_GeographicFeatures_State",
                table: "GeographicFeatures",
                column: "State");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "GeographicFeatures");
        }
    }
}
