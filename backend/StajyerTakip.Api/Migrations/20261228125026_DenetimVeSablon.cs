using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace StajyerTakip.Api.Migrations
{
    /// <inheritdoc />
    public partial class DenetimVeSablon : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Sablon",
                table: "BelgeTurleri",
                type: "text",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "DenetimKayitlari",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Islem = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    Nesne = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: false),
                    Ayrinti = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                    YapanId = table.Column<int>(type: "integer", nullable: false),
                    YapanEposta = table.Column<string>(type: "character varying(254)", maxLength: 254, nullable: false),
                    Zaman = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DenetimKayitlari", x => x.Id);
                });

            migrationBuilder.UpdateData(
                table: "BelgeTurleri",
                keyColumn: "Id",
                keyValue: 1,
                column: "Sablon",
                value: "Başvuru no: {BasvuruNo}\n\nBu sözleşme, {FirmaAdi} (Firma) ile {Universite}, {Fakulte}, {Bolum} bölümü {Sinif}. sınıf öğrencisi {AdSoyad} (Öğrenci) arasında yapılmıştır.\n\nÖğrencinin T.C. kimlik numarası: {TcKimlikNo}\nÖğrenci numarası: {OgrenciNo}\n\n1. Öğrenci, {StajTuru} stajını {BaslangicTarihi} ile {BitisTarihi} tarihleri arasında, {IsGunu} iş günü olarak yapacaktır.\n\n2. Öğrenci, staj süresince Firma'nın çalışma düzenine, iş sağlığı ve güvenliği kurallarına uyar.\n\n3. Öğrenci, staj sırasında öğrendiği Firma bilgilerini üçüncü kişilerle paylaşmaz.\n\n4. Firma, Öğrenci'ye staj konusuna uygun çalışma ortamı sağlar ve bir eğitici personel görevlendirir.\n\nDüzenlenme tarihi: {Tarih}");

            migrationBuilder.UpdateData(
                table: "BelgeTurleri",
                keyColumn: "Id",
                keyValue: 2,
                column: "Sablon",
                value: "Başvuru no: {BasvuruNo}\n\n{Universite} {Fakulte} {Bolum} bölümü öğrencisi {AdSoyad} (öğrenci no: {OgrenciNo}), {StajTuru} stajını yapmak üzere firmamıza kabul edilmiştir.\n\nStaj başlangıç tarihi: {BaslangicTarihi}\nStaj bitiş tarihi: {BitisTarihi}\nStaj süresi: {IsGunu} iş günü\n\n{FirmaAdi}\n\nDüzenlenme tarihi: {Tarih}");

            migrationBuilder.UpdateData(
                table: "BelgeTurleri",
                keyColumn: "Id",
                keyValue: 3,
                column: "Sablon",
                value: null);

            migrationBuilder.UpdateData(
                table: "BelgeTurleri",
                keyColumn: "Id",
                keyValue: 4,
                column: "Sablon",
                value: null);

            migrationBuilder.UpdateData(
                table: "BelgeTurleri",
                keyColumn: "Id",
                keyValue: 5,
                column: "Sablon",
                value: null);

            migrationBuilder.UpdateData(
                table: "BelgeTurleri",
                keyColumn: "Id",
                keyValue: 6,
                column: "Sablon",
                value: null);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "DenetimKayitlari");

            migrationBuilder.DropColumn(
                name: "Sablon",
                table: "BelgeTurleri");
        }
    }
}
