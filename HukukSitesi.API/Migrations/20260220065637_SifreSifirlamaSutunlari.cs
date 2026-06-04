using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HukukSitesi.API.Migrations
{
    /// <inheritdoc />
    public partial class SifreSifirlamaSutunlari : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "SifreSifirlamaKodu",
                table: "Kullanicilar",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "SifreSifirlamaSuresi",
                table: "Kullanicilar",
                type: "datetime2",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "SifreSifirlamaKodu",
                table: "Kullanicilar");

            migrationBuilder.DropColumn(
                name: "SifreSifirlamaSuresi",
                table: "Kullanicilar");
        }
    }
}
