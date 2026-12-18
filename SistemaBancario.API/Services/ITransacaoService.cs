using SistemaBancario.API.DTOs;

namespace SistemaBancario.API.Services;

public interface ITransacaoService
{
    Task<OperacaoResultadoDto> DepositarAsync(int contaId, OperacaoBancariaDto dto, int usuarioId, string role);
    Task<OperacaoResultadoDto> SacarAsync(int contaId, OperacaoBancariaDto dto, int usuarioId, string role);
    Task<IEnumerable<TransacaoResponseDto>> ListarExtratoAsync(int contaId, int usuarioId, string role);
}
