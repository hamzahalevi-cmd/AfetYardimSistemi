using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AfetYardimSistemi.Migrations
{
    /// <inheritdoc />
    public partial class UpdateTalepModel : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "AciliyetSeviyesi",
                table: "Talepler",
                type: "longtext",
                nullable: false)
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<string>(
                name: "Durum",
                table: "Talepler",
                type: "longtext",
                nullable: false)
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<string>(
                name: "IhtiyacTuru",
                table: "Talepler",
                type: "longtext",
                nullable: false)
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<string>(
                name: "Sehir",
                table: "Talepler",
                type: "longtext",
                nullable: false)
                .Annotation("MySql:CharSet", "utf8mb4");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AciliyetSeviyesi",
                table: "Talepler");

            migrationBuilder.DropColumn(
                name: "Durum",
                table: "Talepler");

            migrationBuilder.DropColumn(
                name: "IhtiyacTuru",
                table: "Talepler");

            migrationBuilder.DropColumn(
                name: "Sehir",
                table: "Talepler");
        }
    }
}
