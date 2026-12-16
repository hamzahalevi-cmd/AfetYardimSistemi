using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AfetYardimSistemi.Migrations
{
    /// <inheritdoc />
    public partial class UpdateKaynakModel : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "Sehir",
                table: "Talepler",
                type: "longtext",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "longtext")
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AlterColumn<string>(
                name: "IhtiyacTuru",
                table: "Talepler",
                type: "longtext",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "longtext")
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AlterColumn<string>(
                name: "Durum",
                table: "Talepler",
                type: "longtext",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "longtext")
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AlterColumn<string>(
                name: "AciliyetSeviyesi",
                table: "Talepler",
                type: "longtext",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "longtext")
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AlterColumn<string>(
                name: "Aciklama",
                table: "Talepler",
                type: "longtext",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "longtext")
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AlterColumn<string>(
                name: "Tip",
                table: "Kaynaklar",
                type: "longtext",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "longtext")
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AlterColumn<string>(
                name: "Ad",
                table: "Kaynaklar",
                type: "longtext",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "longtext")
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<bool>(
                name: "KullanildiMi",
                table: "Kaynaklar",
                type: "tinyint(1)",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "Sehir",
                table: "Kaynaklar",
                type: "longtext",
                nullable: true)
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<DateTime>(
                name: "Tarih",
                table: "Eslesmeler",
                type: "datetime(6)",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "VerilenMiktar",
                table: "Eslesmeler",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "KullanildiMi",
                table: "Kaynaklar");

            migrationBuilder.DropColumn(
                name: "Sehir",
                table: "Kaynaklar");

            migrationBuilder.DropColumn(
                name: "Tarih",
                table: "Eslesmeler");

            migrationBuilder.DropColumn(
                name: "VerilenMiktar",
                table: "Eslesmeler");

            migrationBuilder.UpdateData(
                table: "Talepler",
                keyColumn: "Sehir",
                keyValue: null,
                column: "Sehir",
                value: "");

            migrationBuilder.AlterColumn<string>(
                name: "Sehir",
                table: "Talepler",
                type: "longtext",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "longtext",
                oldNullable: true)
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.UpdateData(
                table: "Talepler",
                keyColumn: "IhtiyacTuru",
                keyValue: null,
                column: "IhtiyacTuru",
                value: "");

            migrationBuilder.AlterColumn<string>(
                name: "IhtiyacTuru",
                table: "Talepler",
                type: "longtext",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "longtext",
                oldNullable: true)
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.UpdateData(
                table: "Talepler",
                keyColumn: "Durum",
                keyValue: null,
                column: "Durum",
                value: "");

            migrationBuilder.AlterColumn<string>(
                name: "Durum",
                table: "Talepler",
                type: "longtext",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "longtext",
                oldNullable: true)
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.UpdateData(
                table: "Talepler",
                keyColumn: "AciliyetSeviyesi",
                keyValue: null,
                column: "AciliyetSeviyesi",
                value: "");

            migrationBuilder.AlterColumn<string>(
                name: "AciliyetSeviyesi",
                table: "Talepler",
                type: "longtext",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "longtext",
                oldNullable: true)
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.UpdateData(
                table: "Talepler",
                keyColumn: "Aciklama",
                keyValue: null,
                column: "Aciklama",
                value: "");

            migrationBuilder.AlterColumn<string>(
                name: "Aciklama",
                table: "Talepler",
                type: "longtext",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "longtext",
                oldNullable: true)
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.UpdateData(
                table: "Kaynaklar",
                keyColumn: "Tip",
                keyValue: null,
                column: "Tip",
                value: "");

            migrationBuilder.AlterColumn<string>(
                name: "Tip",
                table: "Kaynaklar",
                type: "longtext",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "longtext",
                oldNullable: true)
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.UpdateData(
                table: "Kaynaklar",
                keyColumn: "Ad",
                keyValue: null,
                column: "Ad",
                value: "");

            migrationBuilder.AlterColumn<string>(
                name: "Ad",
                table: "Kaynaklar",
                type: "longtext",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "longtext",
                oldNullable: true)
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");
        }
    }
}
