using System.ComponentModel.DataAnnotations;
using SistemaBancario.API.Enums;

namespace SistemaBancario.API.DTOs;

public class CriarContaDto
{
    [Required(ErrorMessage = "O tipo de conta é obrigatório.")]
    [EnumDataType(typeof(TipoConta), ErrorMessage = "Tipo inválido. Use 1 (Corrente), 2 (Poupanca) ou 3 (Empresarial).")]
    public TipoConta Tipo { get; set; }

    [Range(typeof(decimal), "0", "0", ErrorMessage = "Contas novas devem ser abertas com saldo zero. Utilize a operação de depósito para adicionar valores.")]
    public decimal SaldoInicial { get; set; } = 0m;
}

public class AtualizarContaDto
{
    [Required(ErrorMessage = "O tipo de conta é obrigatório.")]
    [EnumDataType(typeof(TipoConta), ErrorMessage = "Tipo inválido. Use 1 (Corrente), 2 (Poupanca) ou 3 (Empresarial).")]
    public TipoConta Tipo { get; set; }

    public bool Ativa { get; set; } = true;
}

public class ContaResponseDto
{
    public int Id { get; set; }
    public string NumeroConta { get; set; } = string.Empty;
    public string Tipo { get; set; } = string.Empty;
    public decimal Saldo { get; set; }
    public bool Ativa { get; set; }
    public DateTime DataAbertura { get; set; }
    public int UsuarioId { get; set; }
}
