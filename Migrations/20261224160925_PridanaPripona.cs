using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BlazorServerAplikace.Migrations
{
    /// <inheritdoc />
    public partial class PridanaPripona : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Pripona",
                table: "StlModely",
                type: "TEXT",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<long>(
                name: "VelikostBytu",
                table: "StlModely",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0L);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Pripona",
                table: "StlModely");

            migrationBuilder.DropColumn(
                name: "VelikostBytu",
                table: "StlModely");
        }
    }
}
