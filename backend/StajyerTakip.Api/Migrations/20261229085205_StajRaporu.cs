using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace StajyerTakip.Api.Migrations
{
    /// <inheritdoc />
    public partial class StajRaporu : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Raporlar",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    BasvuruId = table.Column<int>(type: "integer", nullable: false),
                    Durum = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    Aciklama = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    OnaylayanId = table.Column<int>(type: "integer", nullable: true),
                    OnayZamani = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    OkulaTeslimTarihi = table.Column<DateOnly>(type: "date", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Raporlar", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Raporlar_Basvurular_BasvuruId",
                        column: x => x.BasvuruId,
                        principalTable: "Basvurular",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Raporlar_Kullanicilar_OnaylayanId",
                        column: x => x.OnaylayanId,
                        principalTable: "Kullanicilar",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "RaporDosyalari",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    RaporId = table.Column<int>(type: "integer", nullable: false),
                    Ad = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    DepoAdi = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    IcerikTuru = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    Boyut = table.Column<long>(type: "bigint", nullable: false),
                    Imzali = table.Column<bool>(type: "boolean", nullable: false),
                    YuklenmeZamani = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RaporDosyalari", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RaporDosyalari_Raporlar_RaporId",
                        column: x => x.RaporId,
                        principalTable: "Raporlar",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_RaporDosyalari_RaporId",
                table: "RaporDosyalari",
                column: "RaporId");

            migrationBuilder.CreateIndex(
                name: "IX_Raporlar_BasvuruId",
                table: "Raporlar",
                column: "BasvuruId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Raporlar_OnaylayanId",
                table: "Raporlar",
                column: "OnaylayanId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "RaporDosyalari");

            migrationBuilder.DropTable(
                name: "Raporlar");
        }
    }
}
