using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace KingStoreApp.Migrations.KingStoreApp
{
    /// <inheritdoc />
    public partial class DbContext5 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "Sold",
                table: "Votkinsk",
                type: "bit",
                nullable: false,
                defaultValue: true);

            migrationBuilder.AddColumn<bool>(
                name: "Sold",
                table: "Sarapul",
                type: "bit",
                nullable: false,
                defaultValue: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Sold",
                table: "Votkinsk");

            migrationBuilder.DropColumn(
                name: "Sold",
                table: "Sarapul");
        }
    }
}
