using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace StajyerTakip.Api.Migrations
{
    /// <inheritdoc />
    public partial class KullaniciJetonlari : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "KullaniciJetonlari",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    KullaniciId = table.Column<int>(type: "integer", nullable: false),
                    Tur = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    JetonKarmasi = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    SonKullanma = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    KullanilmaZamani = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_KullaniciJetonlari", x => x.Id);
                    table.ForeignKey(
                        name: "FK_KullaniciJetonlari_Kullanicilar_KullaniciId",
                        column: x => x.KullaniciId,
                        principalTable: "Kullanicilar",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_KullaniciJetonlari_JetonKarmasi",
                table: "KullaniciJetonlari",
                column: "JetonKarmasi",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_KullaniciJetonlari_KullaniciId",
                table: "KullaniciJetonlari",
                column: "KullaniciId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "KullaniciJetonlari");
        }
    }
}
