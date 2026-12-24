using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace StajyerTakip.Api.Migrations
{
    /// <inheritdoc />
    public partial class Basvurular : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateSequence<int>(
                name: "BasvuruNoSirasi");

            migrationBuilder.CreateTable(
                name: "Basvurular",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    BasvuruNo = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false, defaultValueSql: "'STJ-' || to_char(now(), 'YYYY') || '-' || lpad(nextval('\"BasvuruNoSirasi\"')::text, 5, '0')"),
                    KullaniciId = table.Column<int>(type: "integer", nullable: false),
                    StajTuru = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    IstenenIsGunu = table.Column<int>(type: "integer", nullable: false),
                    EnErkenBaslangic = table.Column<DateOnly>(type: "date", nullable: false),
                    EnGecBitis = table.Column<DateOnly>(type: "date", nullable: false),
                    TercihEdilenBirim = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    OgrenciNotu = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                    Durum = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    KvkkOnayZamani = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    KvkkMetinSurumu = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    OlusturulmaZamani = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Basvurular", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Basvurular_Kullanicilar_KullaniciId",
                        column: x => x.KullaniciId,
                        principalTable: "Kullanicilar",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "OgrenciProfilleri",
                columns: table => new
                {
                    KullaniciId = table.Column<int>(type: "integer", nullable: false),
                    AdSoyad = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    SifreliTcKimlikNo = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    DogumTarihi = table.Column<DateOnly>(type: "date", nullable: false),
                    Telefon = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    Adres = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    Universite = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    Fakulte = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    Bolum = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    Sinif = table.Column<int>(type: "integer", nullable: false),
                    OgrenciNo = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    GenelNotOrtalamasi = table.Column<decimal>(type: "numeric(3,2)", precision: 3, scale: 2, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OgrenciProfilleri", x => x.KullaniciId);
                    table.ForeignKey(
                        name: "FK_OgrenciProfilleri_Kullanicilar_KullaniciId",
                        column: x => x.KullaniciId,
                        principalTable: "Kullanicilar",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "BasvuruDosyalari",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    BasvuruId = table.Column<int>(type: "integer", nullable: false),
                    Ad = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    DepoAdi = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    IcerikTuru = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    Boyut = table.Column<long>(type: "bigint", nullable: false),
                    YuklenmeZamani = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BasvuruDosyalari", x => x.Id);
                    table.ForeignKey(
                        name: "FK_BasvuruDosyalari_Basvurular_BasvuruId",
                        column: x => x.BasvuruId,
                        principalTable: "Basvurular",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_BasvuruDosyalari_BasvuruId",
                table: "BasvuruDosyalari",
                column: "BasvuruId");

            migrationBuilder.CreateIndex(
                name: "IX_Basvurular_AktifBasvuru",
                table: "Basvurular",
                column: "KullaniciId",
                unique: true,
                filter: "\"Durum\" NOT IN ('Reddedildi', 'OgrenciVazgecti', 'Kapandi')");

            migrationBuilder.CreateIndex(
                name: "IX_Basvurular_BasvuruNo",
                table: "Basvurular",
                column: "BasvuruNo",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "BasvuruDosyalari");

            migrationBuilder.DropTable(
                name: "OgrenciProfilleri");

            migrationBuilder.DropTable(
                name: "Basvurular");

            migrationBuilder.DropSequence(
                name: "BasvuruNoSirasi");
        }
    }
}
