using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TaskManipulator.Infraestructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class Usuarios : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "SALT",
                table: "TB_USUARIO",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "SALT",
                table: "TB_USUARIO");
        }
    }
}
