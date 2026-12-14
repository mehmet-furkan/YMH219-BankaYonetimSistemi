using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BankaYonetim.Data.Migrations
{
    /// <inheritdoc />
    public partial class IlkSema : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Subeler",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Ad = table.Column<string>(type: "TEXT", maxLength: 80, nullable: false),
                    Il = table.Column<string>(type: "TEXT", maxLength: 40, nullable: false),
                    Adres = table.Column<string>(type: "TEXT", maxLength: 250, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Subeler", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Musteriler",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    MusteriNo = table.Column<string>(type: "TEXT", maxLength: 12, nullable: false),
                    Telefon = table.Column<string>(type: "TEXT", maxLength: 15, nullable: false),
                    Eposta = table.Column<string>(type: "TEXT", maxLength: 120, nullable: false),
                    Adres = table.Column<string>(type: "TEXT", maxLength: 250, nullable: false),
                    KayitTarihi = table.Column<DateTime>(type: "TEXT", nullable: false),
                    Aktif = table.Column<bool>(type: "INTEGER", nullable: false),
                    SubeId = table.Column<int>(type: "INTEGER", nullable: false),
                    Tip = table.Column<string>(type: "TEXT", maxLength: 10, nullable: false),
                    Ad = table.Column<string>(type: "TEXT", maxLength: 50, nullable: true),
                    Soyad = table.Column<string>(type: "TEXT", maxLength: 50, nullable: true),
                    Tckn = table.Column<string>(type: "TEXT", maxLength: 11, nullable: true),
                    DogumTarihi = table.Column<DateTime>(type: "TEXT", nullable: true),
                    Unvan = table.Column<string>(type: "TEXT", maxLength: 150, nullable: true),
                    VergiNo = table.Column<string>(type: "TEXT", maxLength: 10, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Musteriler", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Musteriler_Subeler_SubeId",
                        column: x => x.SubeId,
                        principalTable: "Subeler",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Personeller",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    AdSoyad = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    KullaniciAdi = table.Column<string>(type: "TEXT", maxLength: 40, nullable: false),
                    ParolaOzeti = table.Column<string>(type: "TEXT", nullable: false),
                    Tuz = table.Column<string>(type: "TEXT", nullable: false),
                    Rol = table.Column<string>(type: "TEXT", maxLength: 10, nullable: false),
                    Aktif = table.Column<bool>(type: "INTEGER", nullable: false),
                    SubeId = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Personeller", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Personeller_Subeler_SubeId",
                        column: x => x.SubeId,
                        principalTable: "Subeler",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Hesaplar",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Iban = table.Column<string>(type: "TEXT", maxLength: 26, nullable: false),
                    Bakiye = table.Column<decimal>(type: "TEXT", precision: 18, scale: 2, nullable: false),
                    ParaBirimi = table.Column<string>(type: "TEXT", maxLength: 3, nullable: false),
                    AcilisTarihi = table.Column<DateTime>(type: "TEXT", nullable: false),
                    Durum = table.Column<string>(type: "TEXT", maxLength: 10, nullable: false),
                    KapanisTarihi = table.Column<DateTime>(type: "TEXT", nullable: true),
                    MusteriId = table.Column<int>(type: "INTEGER", nullable: false),
                    Tip = table.Column<string>(type: "TEXT", maxLength: 10, nullable: false),
                    VadeBitis = table.Column<DateTime>(type: "TEXT", nullable: true),
                    FaizOrani = table.Column<decimal>(type: "TEXT", precision: 6, scale: 4, nullable: true),
                    GunlukLimit = table.Column<decimal>(type: "TEXT", precision: 18, scale: 2, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Hesaplar", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Hesaplar_Musteriler_MusteriId",
                        column: x => x.MusteriId,
                        principalTable: "Musteriler",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Islemler",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Tur = table.Column<string>(type: "TEXT", maxLength: 12, nullable: false),
                    Tutar = table.Column<decimal>(type: "TEXT", precision: 18, scale: 2, nullable: false),
                    Tarih = table.Column<DateTime>(type: "TEXT", nullable: false),
                    Aciklama = table.Column<string>(type: "TEXT", maxLength: 200, nullable: false),
                    HesapId = table.Column<int>(type: "INTEGER", nullable: false),
                    KarsiHesapId = table.Column<int>(type: "INTEGER", nullable: true),
                    PersonelId = table.Column<int>(type: "INTEGER", nullable: false),
                    RiskPuani = table.Column<int>(type: "INTEGER", nullable: false),
                    RiskNedeni = table.Column<string>(type: "TEXT", maxLength: 200, nullable: false),
                    IncelemeDurumu = table.Column<string>(type: "TEXT", maxLength: 10, nullable: false),
                    EgitimEtiketi = table.Column<bool>(type: "INTEGER", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Islemler", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Islemler_Hesaplar_HesapId",
                        column: x => x.HesapId,
                        principalTable: "Hesaplar",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Islemler_Hesaplar_KarsiHesapId",
                        column: x => x.KarsiHesapId,
                        principalTable: "Hesaplar",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Islemler_Personeller_PersonelId",
                        column: x => x.PersonelId,
                        principalTable: "Personeller",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Hesaplar_Iban",
                table: "Hesaplar",
                column: "Iban",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Hesaplar_MusteriId",
                table: "Hesaplar",
                column: "MusteriId");

            migrationBuilder.CreateIndex(
                name: "IX_Islemler_HesapId",
                table: "Islemler",
                column: "HesapId");

            migrationBuilder.CreateIndex(
                name: "IX_Islemler_KarsiHesapId",
                table: "Islemler",
                column: "KarsiHesapId");

            migrationBuilder.CreateIndex(
                name: "IX_Islemler_PersonelId",
                table: "Islemler",
                column: "PersonelId");

            migrationBuilder.CreateIndex(
                name: "IX_Islemler_RiskPuani",
                table: "Islemler",
                column: "RiskPuani");

            migrationBuilder.CreateIndex(
                name: "IX_Islemler_Tarih",
                table: "Islemler",
                column: "Tarih");

            migrationBuilder.CreateIndex(
                name: "IX_Musteriler_MusteriNo",
                table: "Musteriler",
                column: "MusteriNo",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Musteriler_SubeId",
                table: "Musteriler",
                column: "SubeId");

            migrationBuilder.CreateIndex(
                name: "IX_Musteriler_Tckn",
                table: "Musteriler",
                column: "Tckn",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Musteriler_VergiNo",
                table: "Musteriler",
                column: "VergiNo",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Personeller_KullaniciAdi",
                table: "Personeller",
                column: "KullaniciAdi",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Personeller_SubeId",
                table: "Personeller",
                column: "SubeId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Islemler");

            migrationBuilder.DropTable(
                name: "Hesaplar");

            migrationBuilder.DropTable(
                name: "Personeller");

            migrationBuilder.DropTable(
                name: "Musteriler");

            migrationBuilder.DropTable(
                name: "Subeler");
        }
    }
}
