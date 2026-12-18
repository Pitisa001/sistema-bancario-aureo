using System.ComponentModel.DataAnnotations;
namespace SistemaBancario.API.DTOs;
public sealed class TransferenciaDto
{
    [Range(1, int.MaxValue)] public int ContaOrigemId { get; set; }
    [Range(1, int.MaxValue)] public int ContaDestinoId { get; set; }
    [Range(typeof(decimal), "0.01", "1000000")] public decimal Valor { get; set; }
    [StringLength(200)] public string Descricao { get; set; } = "Transferência entre contas";
}
