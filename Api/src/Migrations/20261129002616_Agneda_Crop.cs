using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Api.Migrations
{
    /// <inheritdoc />
    public partial class Agneda_Crop : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "tfm_agendas",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Name = table.Column<string>(type: "text", nullable: false),
                    MunicipalityId = table.Column<Guid>(type: "uuid", nullable: false),
                    CropIds = table.Column<string>(type: "text", nullable: false),
                    UserId = table.Column<Guid>(type: "uuid", nullable: false),
                    Created = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    Updated = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    Archived = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tfm_agendas", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "tfm_crops",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Kc = table.Column<string>(type: "text", nullable: false),
                    Clima = table.Column<string>(type: "text", nullable: false),
                    Species = table.Column<string>(type: "text", nullable: false),
                    SeedingSeason = table.Column<string>(type: "text", nullable: false),
                    SeedingInit = table.Column<string>(type: "text", nullable: false),
                    SeedingEnd = table.Column<string>(type: "text", nullable: false),
                    HasSeedBed = table.Column<bool>(type: "boolean", nullable: false),
                    HasThinning = table.Column<bool>(type: "boolean", nullable: false),
                    HarvestSeason = table.Column<string>(type: "text", nullable: false),
                    HarvestInit = table.Column<string>(type: "text", nullable: false),
                    HarvestEnd = table.Column<string>(type: "text", nullable: false),
                    DaysToHarvest = table.Column<string>(type: "text", nullable: false),
                    Irrigation = table.Column<string>(type: "text", nullable: false),
                    Created = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    Updated = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    Archived = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tfm_crops", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "tfm_vernaculars",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Species = table.Column<string>(type: "text", nullable: false),
                    VernacularName = table.Column<string>(type: "text", nullable: false),
                    Cultivar = table.Column<string>(type: "text", nullable: false),
                    Locale = table.Column<string>(type: "text", nullable: false),
                    Created = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    Updated = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    Archived = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tfm_vernaculars", x => x.Id);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "tfm_agendas");

            migrationBuilder.DropTable(
                name: "tfm_crops");

            migrationBuilder.DropTable(
                name: "tfm_vernaculars");
        }
    }
}
