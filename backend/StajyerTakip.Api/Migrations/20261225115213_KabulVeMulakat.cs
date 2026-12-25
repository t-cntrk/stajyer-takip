using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace StajyerTakip.Api.Migrations
{
    /// <inheritdoc />
    public partial class KabulVeMulakat : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "EgiticiId",
                table: "Basvurular",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<DateOnly>(
                name: "KesinBaslangic",
                table: "Basvurular",
                type: "date",
                nullable: true);

            migrationBuilder.AddColumn<DateOnly>(
                name: "KesinBitis",
                table: "Basvurular",
                type: "date",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "KesinIsGunu",
                table: "Basvurular",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "SorumluId",
                table: "Basvurular",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "TarihSapmaNedeni",
                table: "Basvurular",
                type: "character varying(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.CreateTable(
                name: "Mulakatlar",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    BasvuruId = table.Column<int>(type: "integer", nullable: false),
                    Zaman = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    Yer = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: false),
                    OlusturulmaZamani = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Mulakatlar", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Mulakatlar_Basvurular_BasvuruId",
                        column: x => x.BasvuruId,
                        principalTable: "Basvurular",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Basvurular_EgiticiId",
                table: "Basvurular",
                column: "EgiticiId");

            migrationBuilder.CreateIndex(
                name: "IX_Basvurular_SorumluId",
                table: "Basvurular",
                column: "SorumluId");

            migrationBuilder.CreateIndex(
                name: "IX_Mulakatlar_BasvuruId",
                table: "Mulakatlar",
                column: "BasvuruId");

            migrationBuilder.AddForeignKey(
                name: "FK_Basvurular_Kullanicilar_EgiticiId",
                table: "Basvurular",
                column: "EgiticiId",
                principalTable: "Kullanicilar",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Basvurular_Kullanicilar_SorumluId",
                table: "Basvurular",
                column: "SorumluId",
                principalTable: "Kullanicilar",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Basvurular_Kullanicilar_EgiticiId",
                table: "Basvurular");

            migrationBuilder.DropForeignKey(
                name: "FK_Basvurular_Kullanicilar_SorumluId",
                table: "Basvurular");

            migrationBuilder.DropTable(
                name: "Mulakatlar");

            migrationBuilder.DropIndex(
                name: "IX_Basvurular_EgiticiId",
                table: "Basvurular");

            migrationBuilder.DropIndex(
                name: "IX_Basvurular_SorumluId",
                table: "Basvurular");

            migrationBuilder.DropColumn(
                name: "EgiticiId",
                table: "Basvurular");

            migrationBuilder.DropColumn(
                name: "KesinBaslangic",
                table: "Basvurular");

            migrationBuilder.DropColumn(
                name: "KesinBitis",
                table: "Basvurular");

            migrationBuilder.DropColumn(
                name: "KesinIsGunu",
                table: "Basvurular");

            migrationBuilder.DropColumn(
                name: "SorumluId",
                table: "Basvurular");

            migrationBuilder.DropColumn(
                name: "TarihSapmaNedeni",
                table: "Basvurular");
        }
    }
}
