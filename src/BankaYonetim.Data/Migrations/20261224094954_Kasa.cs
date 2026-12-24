using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BankaYonetim.Data.Migrations
{
    /// <inheritdoc />
    public partial class Kasa : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "KasaOturumuId",
                table: "Islemler",
                type: "INTEGER",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "KasaOturumlari",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    PersonelId = table.Column<int>(type: "INTEGER", nullable: false),
                    IsTarihi = table.Column<DateTime>(type: "TEXT", nullable: false),
                    AcilisZamani = table.Column<DateTime>(type: "TEXT", nullable: false),
                    Acik = table.Column<bool>(type: "INTEGER", nullable: false),
                    KapanisZamani = table.Column<DateTime>(type: "TEXT", nullable: true),
                    KapatanId = table.Column<int>(type: "INTEGER", nullable: true),
                    FarkAciklamasi = table.Column<string>(type: "TEXT", maxLength: 200, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_KasaOturumlari", x => x.Id);
                    table.ForeignKey(
                        name: "FK_KasaOturumlari_Personeller_KapatanId",
                        column: x => x.KapatanId,
                        principalTable: "Personeller",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_KasaOturumlari_Personeller_PersonelId",
                        column: x => x.PersonelId,
                        principalTable: "Personeller",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "KasaBakiyeleri",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    KasaOturumuId = table.Column<int>(type: "INTEGER", nullable: false),
                    ParaBirimi = table.Column<string>(type: "TEXT", maxLength: 3, nullable: false),
                    Acilis = table.Column<decimal>(type: "TEXT", precision: 18, scale: 2, nullable: false),
                    Giris = table.Column<decimal>(type: "TEXT", precision: 18, scale: 2, nullable: false),
                    Cikis = table.Column<decimal>(type: "TEXT", precision: 18, scale: 2, nullable: false),
                    Sayilan = table.Column<decimal>(type: "TEXT", precision: 18, scale: 2, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_KasaBakiyeleri", x => x.Id);
                    table.ForeignKey(
                        name: "FK_KasaBakiyeleri_KasaOturumlari_KasaOturumuId",
                        column: x => x.KasaOturumuId,
                        principalTable: "KasaOturumlari",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Islemler_KasaOturumuId",
                table: "Islemler",
                column: "KasaOturumuId");

            migrationBuilder.CreateIndex(
                name: "IX_KasaBakiyeleri_KasaOturumuId_ParaBirimi",
                table: "KasaBakiyeleri",
                columns: new[] { "KasaOturumuId", "ParaBirimi" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_KasaOturumlari_IsTarihi",
                table: "KasaOturumlari",
                column: "IsTarihi");

            migrationBuilder.CreateIndex(
                name: "IX_KasaOturumlari_KapatanId",
                table: "KasaOturumlari",
                column: "KapatanId");

            migrationBuilder.CreateIndex(
                name: "IX_KasaOturumlari_PersonelId",
                table: "KasaOturumlari",
                column: "PersonelId",
                unique: true,
                filter: "\"Acik\" = 1");

            migrationBuilder.AddForeignKey(
                name: "FK_Islemler_KasaOturumlari_KasaOturumuId",
                table: "Islemler",
                column: "KasaOturumuId",
                principalTable: "KasaOturumlari",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Islemler_KasaOturumlari_KasaOturumuId",
                table: "Islemler");

            migrationBuilder.DropTable(
                name: "KasaBakiyeleri");

            migrationBuilder.DropTable(
                name: "KasaOturumlari");

            migrationBuilder.DropIndex(
                name: "IX_Islemler_KasaOturumuId",
                table: "Islemler");

            migrationBuilder.DropColumn(
                name: "KasaOturumuId",
                table: "Islemler");
        }
    }
}
