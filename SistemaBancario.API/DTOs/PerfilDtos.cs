using System.ComponentModel.DataAnnotations;

namespace SistemaBancario.API.DTOs;

public sealed class AtualizarPerfilDto
{
    [Required, StringLength(120, MinimumLength = 3)]
    public string Nome { get; set; } = string.Empty;
}

public sealed class AlterarSenhaDto
{
    [Required] public string SenhaAtual { get; set; } = string.Empty;
    [Required, StringLength(72, MinimumLength = 12)]
    [MaxUtf8Bytes(72, ErrorMessage = "A nova senha excede o limite de 72 bytes aceito pelo BCrypt.")]
    public string NovaSenha { get; set; } = string.Empty;
}

public sealed class EncerrarCadastroDto
{
    [Required] public string Senha { get; set; } = string.Empty;
}

public sealed class PerfilResponseDto
{
    public int Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
    public DateTime DataCadastro { get; set; }
}
