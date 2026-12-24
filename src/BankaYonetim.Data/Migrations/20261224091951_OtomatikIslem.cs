using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BankaYonetim.Data.Migrations
{
    /// <inheritdoc />
    public partial class OtomatikIslem : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "Otomatik",
                table: "Islemler",
                type: "INTEGER",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Otomatik",
                table: "Islemler");
        }
    }
}
