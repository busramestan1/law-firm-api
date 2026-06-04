using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HukukSitesi.API.Migrations
{
    /// <inheritdoc />
    public partial class HizmetKapakEklendi : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Slug",
                table: "Hizmetler",
                newName: "KapakResimUrl");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "KapakResimUrl",
                table: "Hizmetler",
                newName: "Slug");
        }
    }
}
