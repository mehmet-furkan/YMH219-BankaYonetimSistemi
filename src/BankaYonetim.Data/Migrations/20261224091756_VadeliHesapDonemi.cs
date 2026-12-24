using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BankaYonetim.Data.Migrations
{
    /// <inheritdoc />
    public partial class VadeliHesapDonemi : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "DonemAnaparasi",
                table: "Hesaplar",
                type: "TEXT",
                precision: 18,
                scale: 2,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "DonemBaslangici",
                table: "Hesaplar",
                type: "TEXT",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IncelemeGerekli",
                table: "Hesaplar",
                type: "INTEGER",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "VadeIslendi",
                table: "Hesaplar",
                type: "INTEGER",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "VadeTalimati",
                table: "Hesaplar",
                type: "TEXT",
                maxLength: 15,
                nullable: true);

            // v1'deki vadeli hesaplar: dönem anaparası ilk giren tutardır. Hesap boş açılıp para sonradan
            // yatırıldıysa faiz o günden başlar. Birden çok para girişi varsa ya da para vadeden sonra girdiyse
            // hesap yönetici incelemesine ayrılır. v1'de talimat yoktu: müşteri istemeden parası yeniden vadeye
            // bağlanmasın diye "vadesize aktar" yazılır; talimat Hesaplar ekranından değiştirilebilir.
            migrationBuilder.Sql("""
                UPDATE Hesaplar SET
                    VadeTalimati = 'VadesizeAktar',
                    VadeIslendi = 0,
                    DonemAnaparasi = COALESCE((SELECT i.Tutar FROM Islemler i
                        WHERE i.HesapId = Hesaplar.Id AND i.Tur IN ('Yatirma', 'GelenHavale')
                        ORDER BY i.Tarih, i.Id LIMIT 1), '0.0'),
                    DonemBaslangici = (SELECT i.Tarih FROM Islemler i
                        WHERE i.HesapId = Hesaplar.Id AND i.Tur IN ('Yatirma', 'GelenHavale')
                          AND substr(i.Tarih, 1, 10) > substr(Hesaplar.AcilisTarihi, 1, 10)
                          AND NOT EXISTS (SELECT 1 FROM Islemler o WHERE o.HesapId = Hesaplar.Id
                              AND o.Tur IN ('Yatirma', 'GelenHavale') AND o.Tarih < i.Tarih)
                        ORDER BY i.Id LIMIT 1),
                    IncelemeGerekli = (SELECT COUNT(*) > 1
                        OR COALESCE(MIN(substr(i.Tarih, 1, 10)) >= substr(Hesaplar.VadeBitis, 1, 10), 0) FROM Islemler i
                        WHERE i.HesapId = Hesaplar.Id AND i.Tur IN ('Yatirma', 'GelenHavale'))
                WHERE Tip = 'Vadeli';
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DonemAnaparasi",
                table: "Hesaplar");

            migrationBuilder.DropColumn(
                name: "DonemBaslangici",
                table: "Hesaplar");

            migrationBuilder.DropColumn(
                name: "IncelemeGerekli",
                table: "Hesaplar");

            migrationBuilder.DropColumn(
                name: "VadeIslendi",
                table: "Hesaplar");

            migrationBuilder.DropColumn(
                name: "VadeTalimati",
                table: "Hesaplar");
        }
    }
}
