using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BankaYonetim.Data.Migrations
{
    /// <inheritdoc />
    public partial class OnayTalepleri : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "OnayTalebiId",
                table: "Islemler",
                type: "INTEGER",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "OnayTalepleri",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Tur = table.Column<string>(type: "TEXT", maxLength: 10, nullable: false),
                    HesapId = table.Column<int>(type: "INTEGER", nullable: false),
                    KarsiHesapId = table.Column<int>(type: "INTEGER", nullable: true),
                    Tutar = table.Column<decimal>(type: "TEXT", precision: 18, scale: 2, nullable: false),
                    Aciklama = table.Column<string>(type: "TEXT", maxLength: 200, nullable: false),
                    Neden = table.Column<int>(type: "INTEGER", nullable: false),
                    RiskPuani = table.Column<int>(type: "INTEGER", nullable: false),
                    RiskNedeni = table.Column<string>(type: "TEXT", maxLength: 200, nullable: false),
                    IsteyenId = table.Column<int>(type: "INTEGER", nullable: false),
                    IstekZamani = table.Column<DateTime>(type: "TEXT", nullable: false),
                    Durum = table.Column<string>(type: "TEXT", maxLength: 12, nullable: false),
                    KararVerenId = table.Column<int>(type: "INTEGER", nullable: true),
                    KararZamani = table.Column<DateTime>(type: "TEXT", nullable: true),
                    KararNotu = table.Column<string>(type: "TEXT", maxLength: 200, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OnayTalepleri", x => x.Id);
                    table.ForeignKey(
                        name: "FK_OnayTalepleri_Hesaplar_HesapId",
                        column: x => x.HesapId,
                        principalTable: "Hesaplar",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_OnayTalepleri_Hesaplar_KarsiHesapId",
                        column: x => x.KarsiHesapId,
                        principalTable: "Hesaplar",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_OnayTalepleri_Personeller_IsteyenId",
                        column: x => x.IsteyenId,
                        principalTable: "Personeller",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_OnayTalepleri_Personeller_KararVerenId",
                        column: x => x.KararVerenId,
                        principalTable: "Personeller",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Islemler_OnayTalebiId",
                table: "Islemler",
                column: "OnayTalebiId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_OnayTalepleri_Durum",
                table: "OnayTalepleri",
                column: "Durum");

            migrationBuilder.CreateIndex(
                name: "IX_OnayTalepleri_HesapId",
                table: "OnayTalepleri",
                column: "HesapId");

            migrationBuilder.CreateIndex(
                name: "IX_OnayTalepleri_IsteyenId",
                table: "OnayTalepleri",
                column: "IsteyenId");

            migrationBuilder.CreateIndex(
                name: "IX_OnayTalepleri_KararVerenId",
                table: "OnayTalepleri",
                column: "KararVerenId");

            migrationBuilder.CreateIndex(
                name: "IX_OnayTalepleri_KarsiHesapId",
                table: "OnayTalepleri",
                column: "KarsiHesapId");

            migrationBuilder.AddForeignKey(
                name: "FK_Islemler_OnayTalepleri_OnayTalebiId",
                table: "Islemler",
                column: "OnayTalebiId",
                principalTable: "OnayTalepleri",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Islemler_OnayTalepleri_OnayTalebiId",
                table: "Islemler");

            migrationBuilder.DropTable(
                name: "OnayTalepleri");

            migrationBuilder.DropIndex(
                name: "IX_Islemler_OnayTalebiId",
                table: "Islemler");

            migrationBuilder.DropColumn(
                name: "OnayTalebiId",
                table: "Islemler");
        }
    }
}
