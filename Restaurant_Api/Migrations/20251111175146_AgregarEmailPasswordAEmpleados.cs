using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Restaurant_Api.Migrations
{
    /// <inheritdoc />
    public partial class AgregarEmailPasswordAEmpleados : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Email",
                schema: "dbo",
                table: "Empleados",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Password",
                schema: "dbo",
                table: "Empleados",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Email",
                schema: "dbo",
                table: "Empleados");

            migrationBuilder.DropColumn(
                name: "Password",
                schema: "dbo",
                table: "Empleados");
        }
    }
}
