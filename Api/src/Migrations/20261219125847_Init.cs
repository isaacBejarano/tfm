using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Api.Migrations
{
    /// <inheritdoc />
    public partial class Init : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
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
                name: "tfm_municipalities",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Name = table.Column<string>(type: "text", nullable: false),
                    Country = table.Column<string>(type: "text", nullable: false),
                    Clima = table.Column<string>(type: "text", nullable: false),
                    Seasons = table.Column<string[]>(type: "text[]", nullable: false),
                    Lat = table.Column<string>(type: "text", nullable: false),
                    Lon = table.Column<string>(type: "text", nullable: false),
                    CodeState = table.Column<string>(type: "text", nullable: false),
                    CodeCounty = table.Column<string>(type: "text", nullable: false),
                    CodeMunicipality = table.Column<string>(type: "text", nullable: false),
                    CodeControl = table.Column<string>(type: "text", nullable: true),
                    Created = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    Updated = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    Archived = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tfm_municipalities", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "tfm_users",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Email = table.Column<string>(type: "text", nullable: false),
                    Password = table.Column<string>(type: "text", nullable: false),
                    Roles = table.Column<string[]>(type: "text[]", nullable: false),
                    Name = table.Column<string>(type: "text", nullable: true),
                    Created = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    Updated = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    Archived = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tfm_users", x => x.Id);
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

            migrationBuilder.CreateTable(
                name: "tfm_agendas",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Name = table.Column<string>(type: "text", nullable: false),
                    SeedingSeason = table.Column<string>(type: "text", nullable: false),
                    UserId = table.Column<Guid>(type: "uuid", nullable: false),
                    MunicipalityId = table.Column<Guid>(type: "uuid", nullable: false),
                    Created = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    Updated = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    Archived = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tfm_agendas", x => x.Id);
                    table.ForeignKey(
                        name: "FK_tfm_agendas_tfm_municipalities_MunicipalityId",
                        column: x => x.MunicipalityId,
                        principalTable: "tfm_municipalities",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_tfm_agendas_tfm_users_UserId",
                        column: x => x.UserId,
                        principalTable: "tfm_users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "tfm_vernaculars_crops",
                columns: table => new
                {
                    CropsId = table.Column<Guid>(type: "uuid", nullable: false),
                    VernacularsId = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tfm_vernaculars_crops", x => new { x.CropsId, x.VernacularsId });
                    table.ForeignKey(
                        name: "FK_tfm_vernaculars_crops_tfm_crops_CropsId",
                        column: x => x.CropsId,
                        principalTable: "tfm_crops",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_tfm_vernaculars_crops_tfm_vernaculars_VernacularsId",
                        column: x => x.VernacularsId,
                        principalTable: "tfm_vernaculars",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "tfm_agendas_crops",
                columns: table => new
                {
                    AgendasId = table.Column<Guid>(type: "uuid", nullable: false),
                    CropsId = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tfm_agendas_crops", x => new { x.AgendasId, x.CropsId });
                    table.ForeignKey(
                        name: "FK_tfm_agendas_crops_tfm_agendas_AgendasId",
                        column: x => x.AgendasId,
                        principalTable: "tfm_agendas",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_tfm_agendas_crops_tfm_crops_CropsId",
                        column: x => x.CropsId,
                        principalTable: "tfm_crops",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_tfm_agendas_MunicipalityId",
                table: "tfm_agendas",
                column: "MunicipalityId");

            migrationBuilder.CreateIndex(
                name: "IX_tfm_agendas_SeedingSeason",
                table: "tfm_agendas",
                column: "SeedingSeason");

            migrationBuilder.CreateIndex(
                name: "IX_tfm_agendas_UserId",
                table: "tfm_agendas",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_tfm_agendas_crops_CropsId",
                table: "tfm_agendas_crops",
                column: "CropsId");

            migrationBuilder.CreateIndex(
                name: "IX_tfm_crops_Clima",
                table: "tfm_crops",
                column: "Clima");

            migrationBuilder.CreateIndex(
                name: "IX_tfm_crops_SeedingSeason",
                table: "tfm_crops",
                column: "SeedingSeason");

            migrationBuilder.CreateIndex(
                name: "IX_tfm_crops_Species",
                table: "tfm_crops",
                column: "Species");

            migrationBuilder.CreateIndex(
                name: "IX_tfm_municipalities_Clima",
                table: "tfm_municipalities",
                column: "Clima");

            migrationBuilder.CreateIndex(
                name: "IX_tfm_users_Email",
                table: "tfm_users",
                column: "Email",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_tfm_vernaculars_Cultivar",
                table: "tfm_vernaculars",
                column: "Cultivar");

            migrationBuilder.CreateIndex(
                name: "IX_tfm_vernaculars_VernacularName",
                table: "tfm_vernaculars",
                column: "VernacularName");

            migrationBuilder.CreateIndex(
                name: "IX_tfm_vernaculars_crops_VernacularsId",
                table: "tfm_vernaculars_crops",
                column: "VernacularsId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "tfm_agendas_crops");

            migrationBuilder.DropTable(
                name: "tfm_vernaculars_crops");

            migrationBuilder.DropTable(
                name: "tfm_agendas");

            migrationBuilder.DropTable(
                name: "tfm_crops");

            migrationBuilder.DropTable(
                name: "tfm_vernaculars");

            migrationBuilder.DropTable(
                name: "tfm_municipalities");

            migrationBuilder.DropTable(
                name: "tfm_users");
        }
    }
}
