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
                    CodeCounty = table.Column<string>(type: "text", nullable: false),
                    CodeMunicipality = table.Column<string>(type: "text", nullable: false),
                    CodeControl = table.Column<string>(type: "text", nullable: true),
                    CodeState = table.Column<string>(type: "text", nullable: false),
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

            migrationBuilder.CreateIndex(
                name: "IX_tfm_users_Email",
                table: "tfm_users",
                column: "Email",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "tfm_municipalities");

            migrationBuilder.DropTable(
                name: "tfm_users");
        }
    }
}
