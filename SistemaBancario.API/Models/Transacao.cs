using SistemaBancario.API.Enums;

namespace SistemaBancario.API.Models;

public class Transacao
{
    public int Id { get; set; }
    public TipoTransacao Tipo { get; set; }
    public decimal Valor { get; set; }
    public decimal TaxaAplicada { get; set; }
    public string Descricao { get; set; } = string.Empty;
    public DateTime DataHora { get; set; } = DateTime.UtcNow;

    public int ContaId { get; set; }
    public Conta? Conta { get; set; }
}
