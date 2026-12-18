using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.EntityFrameworkCore.Infrastructure;
using SistemaBancario.API.Data;

#nullable disable

namespace SistemaBancario.API.Migrations;

[DbContext(typeof(AppDbContext))]
[Migration("20261216170000_AddUserLifecycle")]
public partial class AddUserLifecycle : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<string>(name: "Status", table: "Usuarios", type: "varchar(20)", maxLength: 20, nullable: false, defaultValue: "Ativo");
        migrationBuilder.AddColumn<DateTime>(name: "DataEncerramento", table: "Usuarios", type: "datetime(6)", nullable: true);
        migrationBuilder.AddColumn<int>(name: "TokenVersion", table: "Usuarios", type: "int", nullable: false, defaultValue: 0);
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(name: "Status", table: "Usuarios");
        migrationBuilder.DropColumn(name: "DataEncerramento", table: "Usuarios");
        migrationBuilder.DropColumn(name: "TokenVersion", table: "Usuarios");
    }
}
