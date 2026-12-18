namespace SistemaBancario.API.Models;

public class Usuario
{
    public int Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string SenhaHash { get; set; } = string.Empty;
    public string Role { get; set; } = "Cliente";
    public DateTime DataCadastro { get; set; } = DateTime.UtcNow;
    public string Status { get; set; } = "Ativo";
    public DateTime? DataEncerramento { get; set; }
    public int TokenVersion { get; set; } = 0;

    public ICollection<Conta> Contas { get; set; } = new List<Conta>();
}
