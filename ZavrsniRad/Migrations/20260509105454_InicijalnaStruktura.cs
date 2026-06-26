using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ZavrsniRad.Migrations
{
    /// <inheritdoc />
    public partial class InicijalnaStruktura : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Artikli",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Naziv = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    MjernaJedinica = table.Column<int>(type: "int", nullable: false),
                    TrenutnoStanje = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    IdentifikatorPoslovnice = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Artikli", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Inventure",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DatumStvaranja = table.Column<DateTime>(type: "datetime2", nullable: false),
                    JeZavrsena = table.Column<bool>(type: "bit", nullable: false),
                    IdentifikatorPoslovnice = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Inventure", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "StavkeInventure",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    InventuraId = table.Column<int>(type: "int", nullable: false),
                    ArtiklId = table.Column<int>(type: "int", nullable: false),
                    OcekivanoStanje = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    StvarnoStanje = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StavkeInventure", x => x.Id);
                    table.ForeignKey(
                        name: "FK_StavkeInventure_Artikli_ArtiklId",
                        column: x => x.ArtiklId,
                        principalTable: "Artikli",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_StavkeInventure_Inventure_InventuraId",
                        column: x => x.InventuraId,
                        principalTable: "Inventure",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_StavkeInventure_ArtiklId",
                table: "StavkeInventure",
                column: "ArtiklId");

            migrationBuilder.CreateIndex(
                name: "IX_StavkeInventure_InventuraId",
                table: "StavkeInventure",
                column: "InventuraId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "StavkeInventure");

            migrationBuilder.DropTable(
                name: "Artikli");

            migrationBuilder.DropTable(
                name: "Inventure");
        }
    }
}
