using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using SistemaBancario.API.Data;

#nullable disable

namespace SistemaBancario.API.Migrations;

[DbContext(typeof(AppDbContext))]
[Migration("20261218143000_PreventTransactionHistoryCascade")]
public partial class PreventTransactionHistoryCascade : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_Transacoes_Contas_ContaId",
            table: "Transacoes");

        migrationBuilder.AddForeignKey(
            name: "FK_Transacoes_Contas_ContaId",
            table: "Transacoes",
            column: "ContaId",
            principalTable: "Contas",
            principalColumn: "Id",
            onDelete: ReferentialAction.Restrict);
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_Transacoes_Contas_ContaId",
            table: "Transacoes");

        migrationBuilder.AddForeignKey(
            name: "FK_Transacoes_Contas_ContaId",
            table: "Transacoes",
            column: "ContaId",
            principalTable: "Contas",
            principalColumn: "Id",
            onDelete: ReferentialAction.Cascade);
    }
}
