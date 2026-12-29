using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace StajyerTakip.Api.Migrations
{
    /// <inheritdoc />
    public partial class DevletKatkisiVeOdeme : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "DevletKatkisi",
                table: "BelgeTurleri",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "TeslimAlindi",
                table: "BelgeSurumleri",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.CreateTable(
                name: "DevletKatkilari",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    BasvuruId = table.Column<int>(type: "integer", nullable: false),
                    FirmaImzaTarihi = table.Column<DateOnly>(type: "date", nullable: true),
                    OgrenciyeVerilmeTarihi = table.Column<DateOnly>(type: "date", nullable: true),
                    OkulaTeslimTarihi = table.Column<DateOnly>(type: "date", nullable: true),
                    TeslimEden = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DevletKatkilari", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DevletKatkilari_Basvurular_BasvuruId",
                        column: x => x.BasvuruId,
                        principalTable: "Basvurular",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Odemeler",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    BasvuruId = table.Column<int>(type: "integer", nullable: false),
                    Donem = table.Column<string>(type: "character varying(7)", maxLength: 7, nullable: false),
                    Tutar = table.Column<decimal>(type: "numeric(12,2)", precision: 12, scale: 2, nullable: false),
                    OdemeTarihi = table.Column<DateOnly>(type: "date", nullable: false),
                    DekontAdi = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    DekontDepoAdi = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: true),
                    DekontIcerikTuru = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Odemeler", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Odemeler_Basvurular_BasvuruId",
                        column: x => x.BasvuruId,
                        principalTable: "Basvurular",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.UpdateData(
                table: "BelgeTurleri",
                keyColumn: "Id",
                keyValue: 1,
                column: "DevletKatkisi",
                value: false);

            migrationBuilder.UpdateData(
                table: "BelgeTurleri",
                keyColumn: "Id",
                keyValue: 2,
                column: "DevletKatkisi",
                value: false);

            migrationBuilder.UpdateData(
                table: "BelgeTurleri",
                keyColumn: "Id",
                keyValue: 3,
                column: "DevletKatkisi",
                value: false);

            migrationBuilder.UpdateData(
                table: "BelgeTurleri",
                keyColumn: "Id",
                keyValue: 4,
                column: "DevletKatkisi",
                value: false);

            migrationBuilder.UpdateData(
                table: "BelgeTurleri",
                keyColumn: "Id",
                keyValue: 5,
                column: "DevletKatkisi",
                value: false);

            migrationBuilder.UpdateData(
                table: "BelgeTurleri",
                keyColumn: "Id",
                keyValue: 6,
                column: "DevletKatkisi",
                value: false);

            migrationBuilder.InsertData(
                table: "BelgeTurleri",
                columns: new[] { "Id", "Aciklama", "Ad", "Aktif", "DevletKatkisi", "GecerliStajTuru", "KabulEdilenTurler", "Sablon", "SonTarihGunu", "Yon", "Zorunlu" },
                values: new object[] { 7, null, "Devlet katkısı belgesi", true, true, null, "pdf", "Başvuru no: {BasvuruNo}\n\n{Universite} {Fakulte} {Bolum} bölümü öğrencisi {AdSoyad} (T.C. kimlik no: {TcKimlikNo}, öğrenci no: {OgrenciNo}), firmamızda {StajTuru} staj yapmaktadır.\n\nStaj başlangıç tarihi: {BaslangicTarihi}\nStaj bitiş tarihi: {BitisTarihi}\nStaj süresi: {IsGunu} iş günü\n\nBu belge, staj ücretine ilişkin devlet katkısı işlemlerinde kullanılmak üzere düzenlenmiştir.\n\n{FirmaAdi}\n\nDüzenlenme tarihi: {Tarih}", null, "FirmadanOgrenciye", false });

            migrationBuilder.CreateIndex(
                name: "IX_DevletKatkilari_BasvuruId",
                table: "DevletKatkilari",
                column: "BasvuruId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Odemeler_BasvuruId",
                table: "Odemeler",
                column: "BasvuruId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "DevletKatkilari");

            migrationBuilder.DropTable(
                name: "Odemeler");

            migrationBuilder.DeleteData(
                table: "BelgeTurleri",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DropColumn(
                name: "DevletKatkisi",
                table: "BelgeTurleri");

            migrationBuilder.DropColumn(
                name: "TeslimAlindi",
                table: "BelgeSurumleri");
        }
    }
}
