using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HukukSitesi.API.Migrations
{
    /// <inheritdoc />
    public partial class MesajYonuEklendi : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "MesajYonu",
                table: "IletisimMesajlari",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "MesajYonu",
                table: "IletisimMesajlari");
        }
    }
}
