using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Api.Migrations
{
    /// <inheritdoc />
    public partial class CropVernacularExpanded : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_tfm_vernaculars_Cultivar",
                table: "tfm_vernaculars");

            migrationBuilder.AddColumn<string>(
                name: "VarietyCode",
                table: "tfm_vernaculars",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Hemisphere",
                table: "tfm_crops",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateIndex(
                name: "IX_tfm_vernaculars_Cultivar",
                table: "tfm_vernaculars",
                column: "Cultivar",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_tfm_vernaculars_Cultivar",
                table: "tfm_vernaculars");

            migrationBuilder.DropColumn(
                name: "VarietyCode",
                table: "tfm_vernaculars");

            migrationBuilder.DropColumn(
                name: "Hemisphere",
                table: "tfm_crops");

            migrationBuilder.CreateIndex(
                name: "IX_tfm_vernaculars_Cultivar",
                table: "tfm_vernaculars",
                column: "Cultivar");
        }
    }
}
