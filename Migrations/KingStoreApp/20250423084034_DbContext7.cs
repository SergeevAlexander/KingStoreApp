using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace KingStoreApp.Migrations.KingStoreApp
{
    /// <inheritdoc />
    public partial class DbContext7 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "LineCode",
                table: "Votkinsk",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<DateOnly>(
                name: "ReleaseDate",
                table: "Votkinsk",
                type: "date",
                nullable: true);

            migrationBuilder.AddColumn<DateOnly>(
                name: "SoldDate",
                table: "Votkinsk",
                type: "date",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "LineCode",
                table: "Sarapul",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<DateOnly>(
                name: "ReleaseDate",
                table: "Sarapul",
                type: "date",
                nullable: true);

            migrationBuilder.AddColumn<DateOnly>(
                name: "SoldDate",
                table: "Sarapul",
                type: "date",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "LineCode",
                table: "Votkinsk");

            migrationBuilder.DropColumn(
                name: "ReleaseDate",
                table: "Votkinsk");

            migrationBuilder.DropColumn(
                name: "SoldDate",
                table: "Votkinsk");

            migrationBuilder.DropColumn(
                name: "LineCode",
                table: "Sarapul");

            migrationBuilder.DropColumn(
                name: "ReleaseDate",
                table: "Sarapul");

            migrationBuilder.DropColumn(
                name: "SoldDate",
                table: "Sarapul");
        }
    }
}
