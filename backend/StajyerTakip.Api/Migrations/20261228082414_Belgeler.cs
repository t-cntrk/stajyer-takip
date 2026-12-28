using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace StajyerTakip.Api.Migrations
{
    /// <inheritdoc />
    public partial class Belgeler : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "BelgeTurleri",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Ad = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    Aciklama = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    Yon = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    Zorunlu = table.Column<bool>(type: "boolean", nullable: false),
                    GecerliStajTuru = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    KabulEdilenTurler = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    SonTarihGunu = table.Column<int>(type: "integer", nullable: true),
                    Aktif = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BelgeTurleri", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Belgeler",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    BasvuruId = table.Column<int>(type: "integer", nullable: false),
                    BelgeTuruId = table.Column<int>(type: "integer", nullable: false),
                    Durum = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    SonTarih = table.Column<DateOnly>(type: "date", nullable: true),
                    Aciklama = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    GonderimZamani = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Belgeler", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Belgeler_Basvurular_BasvuruId",
                        column: x => x.BasvuruId,
                        principalTable: "Basvurular",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Belgeler_BelgeTurleri_BelgeTuruId",
                        column: x => x.BelgeTuruId,
                        principalTable: "BelgeTurleri",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "BelgeSurumleri",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    BelgeId = table.Column<int>(type: "integer", nullable: false),
                    Ad = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    DepoAdi = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    IcerikTuru = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    Boyut = table.Column<long>(type: "bigint", nullable: false),
                    YukleyenId = table.Column<int>(type: "integer", nullable: false),
                    YuklenmeZamani = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BelgeSurumleri", x => x.Id);
                    table.ForeignKey(
                        name: "FK_BelgeSurumleri_Belgeler_BelgeId",
                        column: x => x.BelgeId,
                        principalTable: "Belgeler",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_BelgeSurumleri_Kullanicilar_YukleyenId",
                        column: x => x.YukleyenId,
                        principalTable: "Kullanicilar",
                        principalColumn: "Id");
                });

            migrationBuilder.InsertData(
                table: "BelgeTurleri",
                columns: new[] { "Id", "Aciklama", "Ad", "Aktif", "GecerliStajTuru", "KabulEdilenTurler", "SonTarihGunu", "Yon", "Zorunlu" },
                values: new object[,]
                {
                    { 1, null, "Staj sözleşmesi", true, null, "pdf", 7, "FirmadanOgrenciye", true },
                    { 2, null, "Staj kabul formu", true, null, "pdf", 7, "FirmadanOgrenciye", true },
                    { 3, null, "Kimlik fotokopisi", true, null, "pdf,jpg,png", 7, "OgrencidenFirmaya", true },
                    { 4, null, "İkametgâh belgesi", true, null, "pdf,jpg,png", 7, "OgrencidenFirmaya", true },
                    { 5, null, "Sağlık raporu", true, null, "pdf,jpg,png", 7, "OgrencidenFirmaya", true },
                    { 6, "Okuldan alınan, stajın zorunlu olduğunu gösteren belge", "Zorunlu staj belgesi", true, "Zorunlu", "pdf,jpg,png", 7, "OgrencidenFirmaya", true }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Belgeler_BasvuruId",
                table: "Belgeler",
                column: "BasvuruId");

            migrationBuilder.CreateIndex(
                name: "IX_Belgeler_BelgeTuruId",
                table: "Belgeler",
                column: "BelgeTuruId");

            migrationBuilder.CreateIndex(
                name: "IX_BelgeSurumleri_BelgeId",
                table: "BelgeSurumleri",
                column: "BelgeId");

            migrationBuilder.CreateIndex(
                name: "IX_BelgeSurumleri_YukleyenId",
                table: "BelgeSurumleri",
                column: "YukleyenId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "BelgeSurumleri");

            migrationBuilder.DropTable(
                name: "Belgeler");

            migrationBuilder.DropTable(
                name: "BelgeTurleri");
        }
    }
}
