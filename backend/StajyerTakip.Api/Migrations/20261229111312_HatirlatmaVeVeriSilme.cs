using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace StajyerTakip.Api.Migrations
{
    /// <inheritdoc />
    public partial class HatirlatmaVeVeriSilme : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "HatirlatmaZamani",
                table: "Raporlar",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "SilinmeZamani",
                table: "Kullanicilar",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "HatirlatmaZamani",
                table: "Belgeler",
                type: "timestamp with time zone",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "HatirlatmaZamani",
                table: "Raporlar");

            migrationBuilder.DropColumn(
                name: "SilinmeZamani",
                table: "Kullanicilar");

            migrationBuilder.DropColumn(
                name: "HatirlatmaZamani",
                table: "Belgeler");
        }
    }
}
