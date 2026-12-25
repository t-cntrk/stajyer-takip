using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace StajyerTakip.Api.Migrations
{
    /// <inheritdoc />
    public partial class DurumGecmisi : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "DurumNedenleri",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Durum = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    Ad = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    Aktif = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DurumNedenleri", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "DurumGecmisi",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    BasvuruId = table.Column<int>(type: "integer", nullable: false),
                    OncekiDurum = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: true),
                    YeniDurum = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    NedenId = table.Column<int>(type: "integer", nullable: true),
                    Aciklama = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                    YapanId = table.Column<int>(type: "integer", nullable: false),
                    Zaman = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DurumGecmisi", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DurumGecmisi_Basvurular_BasvuruId",
                        column: x => x.BasvuruId,
                        principalTable: "Basvurular",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_DurumGecmisi_DurumNedenleri_NedenId",
                        column: x => x.NedenId,
                        principalTable: "DurumNedenleri",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_DurumGecmisi_Kullanicilar_YapanId",
                        column: x => x.YapanId,
                        principalTable: "Kullanicilar",
                        principalColumn: "Id");
                });

            migrationBuilder.InsertData(
                table: "DurumNedenleri",
                columns: new[] { "Id", "Ad", "Aktif", "Durum" },
                values: new object[,]
                {
                    { 1, "Kontenjan dolu", true, "Reddedildi" },
                    { 2, "Tarihler uygun değil", true, "Reddedildi" },
                    { 3, "Bölüm uygun değil", true, "Reddedildi" },
                    { 4, "Mülakat olumsuz", true, "Reddedildi" },
                    { 5, "Diğer", true, "Reddedildi" },
                    { 6, "Başka yerde staj buldu", true, "OgrenciVazgecti" },
                    { 7, "Kişisel nedenler", true, "OgrenciVazgecti" },
                    { 8, "Tarihler uymadı", true, "OgrenciVazgecti" },
                    { 9, "Diğer", true, "OgrenciVazgecti" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_DurumGecmisi_BasvuruId",
                table: "DurumGecmisi",
                column: "BasvuruId");

            migrationBuilder.CreateIndex(
                name: "IX_DurumGecmisi_NedenId",
                table: "DurumGecmisi",
                column: "NedenId");

            migrationBuilder.CreateIndex(
                name: "IX_DurumGecmisi_YapanId",
                table: "DurumGecmisi",
                column: "YapanId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "DurumGecmisi");

            migrationBuilder.DropTable(
                name: "DurumNedenleri");
        }
    }
}
