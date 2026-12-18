using System.ComponentModel.DataAnnotations;

namespace SistemaBancario.API.DTOs;

public class OperacaoBancariaDto
{
    [Required(ErrorMessage = "O valor é obrigatório.")]
    [Range(0.01, 1000000, ErrorMessage = "O valor da operação deve ser maior que zero.")]
    public decimal Valor { get; set; }

    [StringLength(200, ErrorMessage = "A descrição pode ter no máximo 200 caracteres.")]
    public string Descricao { get; set; } = string.Empty;
}

public class TransacaoResponseDto
{
    public int Id { get; set; }
    public string Tipo { get; set; } = string.Empty;
    public decimal Valor { get; set; }
    public decimal TaxaAplicada { get; set; }
    public string Descricao { get; set; } = string.Empty;
    public DateTime DataHora { get; set; }
    public int ContaId { get; set; }
}

public class OperacaoResultadoDto
{
    public string Mensagem { get; set; } = string.Empty;
    public decimal SaldoAtual { get; set; }
    public TransacaoResponseDto Transacao { get; set; } = new();
}
