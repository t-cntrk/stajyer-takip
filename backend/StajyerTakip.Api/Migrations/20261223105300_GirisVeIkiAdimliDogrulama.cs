using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace StajyerTakip.Api.Migrations
{
    /// <inheritdoc />
    public partial class GirisVeIkiAdimliDogrulama : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "GuvenlikDamgasi",
                table: "Kullanicilar",
                type: "character varying(32)",
                maxLength: 32,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<int>(
                name: "HataliGirisSayisi",
                table: "Kullanicilar",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<bool>(
                name: "IkiAdimliDogrulama",
                table: "Kullanicilar",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "KilitBitisi",
                table: "Kullanicilar",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "KodKarmasi",
                table: "KullaniciJetonlari",
                type: "character varying(64)",
                maxLength: 64,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "GuvenlikDamgasi",
                table: "Kullanicilar");

            migrationBuilder.DropColumn(
                name: "HataliGirisSayisi",
                table: "Kullanicilar");

            migrationBuilder.DropColumn(
                name: "IkiAdimliDogrulama",
                table: "Kullanicilar");

            migrationBuilder.DropColumn(
                name: "KilitBitisi",
                table: "Kullanicilar");

            migrationBuilder.DropColumn(
                name: "KodKarmasi",
                table: "KullaniciJetonlari");
        }
    }
}
