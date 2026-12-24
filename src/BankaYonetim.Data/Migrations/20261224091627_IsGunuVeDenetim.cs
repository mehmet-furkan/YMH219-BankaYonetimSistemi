using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BankaYonetim.Data.Migrations
{
    /// <inheritdoc />
    public partial class IsGunuVeDenetim : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "DenetimKayitlari",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Zaman = table.Column<DateTime>(type: "TEXT", nullable: false),
                    IsTarihi = table.Column<DateTime>(type: "TEXT", nullable: false),
                    PersonelId = table.Column<int>(type: "INTEGER", nullable: true),
                    Olay = table.Column<string>(type: "TEXT", maxLength: 60, nullable: false),
                    Aciklama = table.Column<string>(type: "TEXT", maxLength: 300, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DenetimKayitlari", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DenetimKayitlari_Personeller_PersonelId",
                        column: x => x.PersonelId,
                        principalTable: "Personeller",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "IsGunleri",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Tarih = table.Column<DateTime>(type: "TEXT", nullable: false),
                    Acik = table.Column<bool>(type: "INTEGER", nullable: false),
                    KapanisZamani = table.Column<DateTime>(type: "TEXT", nullable: true),
                    KapatanId = table.Column<int>(type: "INTEGER", nullable: true),
                    Ozet = table.Column<string>(type: "TEXT", maxLength: 500, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_IsGunleri", x => x.Id);
                    table.ForeignKey(
                        name: "FK_IsGunleri_Personeller_KapatanId",
                        column: x => x.KapatanId,
                        principalTable: "Personeller",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_DenetimKayitlari_IsTarihi",
                table: "DenetimKayitlari",
                column: "IsTarihi");

            migrationBuilder.CreateIndex(
                name: "IX_DenetimKayitlari_PersonelId",
                table: "DenetimKayitlari",
                column: "PersonelId");

            migrationBuilder.CreateIndex(
                name: "IX_IsGunleri_KapatanId",
                table: "IsGunleri",
                column: "KapatanId");

            migrationBuilder.CreateIndex(
                name: "IX_IsGunleri_Tarih",
                table: "IsGunleri",
                column: "Tarih",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "DenetimKayitlari");

            migrationBuilder.DropTable(
                name: "IsGunleri");
        }
    }
}
