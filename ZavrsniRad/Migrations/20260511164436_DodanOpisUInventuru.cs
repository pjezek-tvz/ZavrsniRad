using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ZavrsniRad.Migrations
{
    /// <inheritdoc />
    public partial class DodanOpisUInventuru : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Opis",
                table: "Inventure",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Opis",
                table: "Inventure");
        }
    }
}
