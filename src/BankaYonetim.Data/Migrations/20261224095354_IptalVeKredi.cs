using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BankaYonetim.Data.Migrations
{
    /// <inheritdoc />
    public partial class IptalVeKredi : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "GrupNo",
                table: "Islemler",
                type: "TEXT",
                maxLength: 32,
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IptalEdildi",
                table: "Islemler",
                type: "INTEGER",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<int>(
                name: "IptalEdilenId",
                table: "Islemler",
                type: "INTEGER",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "Krediler",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    KrediNo = table.Column<string>(type: "TEXT", maxLength: 12, nullable: false),
                    MusteriId = table.Column<int>(type: "INTEGER", nullable: false),
                    HesapId = table.Column<int>(type: "INTEGER", nullable: false),
                    Tutar = table.Column<decimal>(type: "TEXT", precision: 18, scale: 2, nullable: false),
                    VadeAy = table.Column<int>(type: "INTEGER", nullable: false),
                    AylikFaiz = table.Column<decimal>(type: "TEXT", precision: 6, scale: 4, nullable: false),
                    AylikGelir = table.Column<decimal>(type: "TEXT", precision: 18, scale: 2, nullable: false),
                    DigerTaksitler = table.Column<decimal>(type: "TEXT", precision: 18, scale: 2, nullable: false),
                    Puan = table.Column<int>(type: "INTEGER", nullable: false),
                    PuanAyrintisi = table.Column<string>(type: "TEXT", maxLength: 500, nullable: false),
                    BasvuranId = table.Column<int>(type: "INTEGER", nullable: false),
                    BasvuruZamani = table.Column<DateTime>(type: "TEXT", nullable: false),
                    Durum = table.Column<string>(type: "TEXT", maxLength: 12, nullable: false),
                    KararVerenId = table.Column<int>(type: "INTEGER", nullable: true),
                    KararZamani = table.Column<DateTime>(type: "TEXT", nullable: true),
                    KararNotu = table.Column<string>(type: "TEXT", maxLength: 200, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Krediler", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Krediler_Hesaplar_HesapId",
                        column: x => x.HesapId,
                        principalTable: "Hesaplar",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Krediler_Musteriler_MusteriId",
                        column: x => x.MusteriId,
                        principalTable: "Musteriler",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Krediler_Personeller_BasvuranId",
                        column: x => x.BasvuranId,
                        principalTable: "Personeller",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Krediler_Personeller_KararVerenId",
                        column: x => x.KararVerenId,
                        principalTable: "Personeller",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "KrediTaksitleri",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    KrediId = table.Column<int>(type: "INTEGER", nullable: false),
                    Sira = table.Column<int>(type: "INTEGER", nullable: false),
                    VadeTarihi = table.Column<DateTime>(type: "TEXT", nullable: false),
                    Anapara = table.Column<decimal>(type: "TEXT", precision: 18, scale: 2, nullable: false),
                    Faiz = table.Column<decimal>(type: "TEXT", precision: 18, scale: 2, nullable: false),
                    Kkdf = table.Column<decimal>(type: "TEXT", precision: 18, scale: 2, nullable: false),
                    Bsmv = table.Column<decimal>(type: "TEXT", precision: 18, scale: 2, nullable: false),
                    KalanAnapara = table.Column<decimal>(type: "TEXT", precision: 18, scale: 2, nullable: false),
                    OdemeTarihi = table.Column<DateTime>(type: "TEXT", nullable: true),
                    OdenenGecikme = table.Column<decimal>(type: "TEXT", precision: 18, scale: 2, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_KrediTaksitleri", x => x.Id);
                    table.ForeignKey(
                        name: "FK_KrediTaksitleri_Krediler_KrediId",
                        column: x => x.KrediId,
                        principalTable: "Krediler",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Islemler_GrupNo",
                table: "Islemler",
                column: "GrupNo");

            migrationBuilder.CreateIndex(
                name: "IX_Islemler_IptalEdilenId",
                table: "Islemler",
                column: "IptalEdilenId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Krediler_BasvuranId",
                table: "Krediler",
                column: "BasvuranId");

            migrationBuilder.CreateIndex(
                name: "IX_Krediler_HesapId",
                table: "Krediler",
                column: "HesapId");

            migrationBuilder.CreateIndex(
                name: "IX_Krediler_KararVerenId",
                table: "Krediler",
                column: "KararVerenId");

            migrationBuilder.CreateIndex(
                name: "IX_Krediler_KrediNo",
                table: "Krediler",
                column: "KrediNo",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Krediler_MusteriId",
                table: "Krediler",
                column: "MusteriId");

            migrationBuilder.CreateIndex(
                name: "IX_KrediTaksitleri_KrediId_Sira",
                table: "KrediTaksitleri",
                columns: new[] { "KrediId", "Sira" },
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Islemler_Islemler_IptalEdilenId",
                table: "Islemler",
                column: "IptalEdilenId",
                principalTable: "Islemler",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Islemler_Islemler_IptalEdilenId",
                table: "Islemler");

            migrationBuilder.DropTable(
                name: "KrediTaksitleri");

            migrationBuilder.DropTable(
                name: "Krediler");

            migrationBuilder.DropIndex(
                name: "IX_Islemler_GrupNo",
                table: "Islemler");

            migrationBuilder.DropIndex(
                name: "IX_Islemler_IptalEdilenId",
                table: "Islemler");

            migrationBuilder.DropColumn(
                name: "GrupNo",
                table: "Islemler");

            migrationBuilder.DropColumn(
                name: "IptalEdildi",
                table: "Islemler");

            migrationBuilder.DropColumn(
                name: "IptalEdilenId",
                table: "Islemler");
        }
    }
}
