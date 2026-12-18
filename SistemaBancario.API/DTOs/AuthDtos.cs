using System.ComponentModel.DataAnnotations;
using System.Text;

namespace SistemaBancario.API.DTOs;

public class RegistroDto
{
    [Required(ErrorMessage = "O nome é obrigatório.")]
    [StringLength(120, MinimumLength = 3, ErrorMessage = "O nome deve ter entre 3 e 120 caracteres.")]
    public string Nome { get; set; } = string.Empty;

    [Required(ErrorMessage = "O e-mail é obrigatório.")]
    [EmailAddress(ErrorMessage = "Informe um e-mail válido.")]
    [StringLength(150, ErrorMessage = "O e-mail deve ter no máximo 150 caracteres.")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "A senha é obrigatória.")]
    [StringLength(72, MinimumLength = 12, ErrorMessage = "A senha deve ter entre 12 e 72 caracteres.")]
    [MaxUtf8Bytes(72, ErrorMessage = "A senha excede o limite de 72 bytes aceito pelo BCrypt.")]
    public string Senha { get; set; } = string.Empty;

}

public class LoginDto
{
    [Required(ErrorMessage = "O e-mail é obrigatório.")]
    [EmailAddress(ErrorMessage = "E-mail inválido.")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "A senha é obrigatória.")]
    public string Senha { get; set; } = string.Empty;
}

public class AuthResponseDto
{
    public string Token { get; set; } = string.Empty;
    public DateTime Expiracao { get; set; }
    public int UsuarioId { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
}

/// <summary>Impede que uma senha UTF-8 exceda o limite de entrada do BCrypt.</summary>
[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field | AttributeTargets.Parameter)]
public sealed class MaxUtf8BytesAttribute : ValidationAttribute
{
    private readonly int _maximumBytes;

    public MaxUtf8BytesAttribute(int maximumBytes) => _maximumBytes = maximumBytes;

    public override bool IsValid(object? value)
    {
        if (value is not string text)
            return true;

        return Encoding.UTF8.GetByteCount(text) <= _maximumBytes;
    }
}
