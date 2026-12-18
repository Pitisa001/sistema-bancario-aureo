using SistemaBancario.API.Enums;

namespace SistemaBancario.API.Models;

public class Conta
{
    public int Id { get; set; }
    public string NumeroConta { get; set; } = string.Empty;
    public TipoConta Tipo { get; set; }
    public decimal Saldo { get; set; } = 0m;
    public bool Ativa { get; set; } = true;
    public DateTime DataAbertura { get; set; } = DateTime.UtcNow;

    public int UsuarioId { get; set; }
    public Usuario? Usuario { get; set; }

    public ICollection<Transacao> Transacoes { get; set; } = new List<Transacao>();
}
